using System;
using System.Linq;
using System.Threading.Tasks;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Validation;
using Xunit;

namespace simple_cms.Cms.Pages;

public class PageAppServiceTests : CmsTestBase<CmsTestBaseModule>
{
    private readonly IPageAppService _pageAppService;
    private readonly ICurrentTenant _currentTenant;

    public PageAppServiceTests()
    {
        _pageAppService = GetRequiredService<IPageAppService>();
        _currentTenant = GetRequiredService<ICurrentTenant>();
    }

    private Task<PageDto> CreateAsync(string title, string slug, string content = "<p>body</p>")
    {
        return _pageAppService.CreateAsync(new CreateUpdatePageDto
        {
            Title = title,
            Slug = slug,
            Content = content
        });
    }

    [Fact]
    public async Task Should_Create_And_Read_Back_A_Page()
    {
        var created = await CreateAsync("About Us", "about-us", "<h1>About</h1>");

        var fetched = await _pageAppService.GetAsync(created.Id);

        fetched.Title.ShouldBe("About Us");
        fetched.Slug.ShouldBe("about-us");
        fetched.Content.ShouldBe("<h1>About</h1>");
    }

    [Fact]
    public async Task Should_Record_Auditing_Information()
    {
        var created = await CreateAsync("Audited", "audited");

        created.CreationTime.ShouldBeGreaterThan(DateTime.MinValue);
        created.CreatorId.ShouldBe(Guid.Parse(FakeCurrentPrincipalAccessor.TestUserId));

        var updated = await _pageAppService.UpdateAsync(created.Id, new CreateUpdatePageDto
        {
            Title = "Audited v2",
            Slug = "audited",
            Content = "<p>changed</p>"
        });

        updated.LastModificationTime.ShouldNotBeNull();
        updated.LastModifierId.ShouldBe(Guid.Parse(FakeCurrentPrincipalAccessor.TestUserId));
    }

    [Fact]
    public async Task Should_Reject_Title_Longer_Than_Max_Length()
    {
        var tooLong = new string('x', PageConsts.MaxTitleLength + 1);

        // Caught by validation, so the database never sees an oversized value.
        await Should.ThrowAsync<AbpValidationException>(() => CreateAsync(tooLong, "too-long"));
    }

    [Fact]
    public async Task Should_Reject_Malformed_Slug()
    {
        await Should.ThrowAsync<AbpValidationException>(() => CreateAsync("Bad Slug", "Not A Slug!"));
    }

    [Fact]
    public async Task Should_Reject_Duplicate_Slug()
    {
        await CreateAsync("First", "unique-slug");

        await Should.ThrowAsync<PageSlugAlreadyExistsException>(() => CreateAsync("Second", "unique-slug"));
    }

    [Fact]
    public async Task Should_Filter_Case_Insensitively()
    {
        await CreateAsync("Contact Us", "contact-us");
        await CreateAsync("Pricing", "pricing");

        var result = await _pageAppService.GetListAsync(new GetPagesInput { Filter = "CONTACT" });

        result.TotalCount.ShouldBe(1);
        result.Items.Single().Slug.ShouldBe("contact-us");
    }

    [Fact]
    public async Task Should_Page_Results_And_Report_Total_Count()
    {
        await CreateAsync("Page A", "page-a");
        await CreateAsync("Page B", "page-b");
        await CreateAsync("Page C", "page-c");

        var firstPage = await _pageAppService.GetListAsync(
            new GetPagesInput { MaxResultCount = 2, SkipCount = 0, Sorting = "Slug" });

        // TotalCount reflects every match, not just the returned slice.
        firstPage.TotalCount.ShouldBe(3);
        firstPage.Items.Count.ShouldBe(2);
        firstPage.Items.Select(i => i.Slug).ShouldBe(new[] { "page-a", "page-b" });

        var secondPage = await _pageAppService.GetListAsync(
            new GetPagesInput { MaxResultCount = 2, SkipCount = 2, Sorting = "Slug" });

        secondPage.Items.Single().Slug.ShouldBe("page-c");
    }

    [Fact]
    public async Task Should_Soft_Delete_And_Hide_From_List()
    {
        var created = await CreateAsync("Temporary", "temporary");

        await _pageAppService.DeleteAsync(created.Id);

        var list = await _pageAppService.GetListAsync(new GetPagesInput { Filter = "temporary" });
        list.TotalCount.ShouldBe(0);

        await Should.ThrowAsync<EntityNotFoundException>(() => _pageAppService.GetAsync(created.Id));
    }

    [Fact]
    public async Task Should_Serve_By_Slug_And_Refresh_Cache_On_Update()
    {
        var created = await CreateAsync("Cached", "cached", "<p>v1</p>");

        // Populates the distributed cache.
        (await _pageAppService.GetBySlugAsync("cached")).Content.ShouldBe("<p>v1</p>");

        await _pageAppService.UpdateAsync(created.Id, new CreateUpdatePageDto
        {
            Title = "Cached",
            Slug = "cached",
            Content = "<p>v2</p>"
        });

        // Stale content here would mean invalidation is broken.
        (await _pageAppService.GetBySlugAsync("cached")).Content.ShouldBe("<p>v2</p>");
    }

    [Fact]
    public async Task Should_Have_Only_One_Home_Page_At_A_Time()
    {
        var first = await CreateAsync("First", "first-home");
        var second = await CreateAsync("Second", "second-home");

        await _pageAppService.SetAsHomePageAsync(first.Id);
        (await _pageAppService.GetHomePageAsync())!.Slug.ShouldBe("first-home");

        // Promoting another page must demote the previous one, not add a second home.
        await _pageAppService.SetAsHomePageAsync(second.Id);

        (await _pageAppService.GetHomePageAsync())!.Slug.ShouldBe("second-home");
        (await _pageAppService.GetAsync(first.Id)).IsHomePage.ShouldBeFalse();
        (await _pageAppService.GetAsync(second.Id)).IsHomePage.ShouldBeTrue();
    }

    [Fact]
    public async Task Should_Return_Null_Home_Page_When_None_Selected()
    {
        await CreateAsync("Ordinary", "ordinary");

        (await _pageAppService.GetHomePageAsync()).ShouldBeNull();
    }

    [Fact]
    public async Task Should_Expose_Navigation_And_Refresh_It_On_Change()
    {
        var page = await CreateAsync("Original Title", "nav-page");

        var navigation = await _pageAppService.GetNavigationAsync();
        navigation.ShouldContain(n => n.Slug == "nav-page" && n.Title == "Original Title");

        await _pageAppService.UpdateAsync(page.Id, new CreateUpdatePageDto
        {
            Title = "Renamed",
            Slug = "nav-page",
            Content = "<p>body</p>"
        });

        // A stale menu title here would mean the navigation cache is not invalidated.
        var refreshed = await _pageAppService.GetNavigationAsync();
        refreshed.ShouldContain(n => n.Slug == "nav-page" && n.Title == "Renamed");
    }

    [Fact]
    public async Task Should_Round_Trip_Markdown_Flag()
    {
        var created = await _pageAppService.CreateAsync(new CreateUpdatePageDto
        {
            Title = "Markdown Page",
            Slug = "markdown-page",
            Content = "# Heading",
            IsMarkdown = true
        });

        created.IsMarkdown.ShouldBeTrue();
        (await _pageAppService.GetBySlugAsync("markdown-page")).IsMarkdown.ShouldBeTrue();
    }

    [Fact]
    public async Task Should_Isolate_Content_Between_Tenants()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();

        using (_currentTenant.Change(tenantA))
        {
            await CreateAsync("Tenant A Home", "shared-slug", "<p>A</p>");
        }

        using (_currentTenant.Change(tenantB))
        {
            // The same slug is free for another tenant: uniqueness is per tenant.
            await CreateAsync("Tenant B Home", "shared-slug", "<p>B</p>");

            var list = await _pageAppService.GetListAsync(new GetPagesInput());
            list.TotalCount.ShouldBe(1);
            list.Items.Single().Title.ShouldBe("Tenant B Home");

            (await _pageAppService.GetBySlugAsync("shared-slug")).Content.ShouldBe("<p>B</p>");
        }

        using (_currentTenant.Change(tenantA))
        {
            var list = await _pageAppService.GetListAsync(new GetPagesInput());
            list.TotalCount.ShouldBe(1);
            list.Items.Single().Title.ShouldBe("Tenant A Home");

            (await _pageAppService.GetBySlugAsync("shared-slug")).Content.ShouldBe("<p>A</p>");
        }
    }
}
