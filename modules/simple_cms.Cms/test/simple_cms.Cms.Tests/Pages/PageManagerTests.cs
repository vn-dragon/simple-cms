using System;
using System.Threading.Tasks;
using Shouldly;
using Volo.Abp.Domain.Repositories;
using Xunit;

namespace simple_cms.Cms.Pages;

public class PageManagerTests : CmsTestBase<CmsTestBaseModule>
{
    private readonly PageManager _pageManager;
    private readonly IRepository<Page, Guid> _pageRepository;

    public PageManagerTests()
    {
        _pageManager = GetRequiredService<PageManager>();
        _pageRepository = GetRequiredService<IRepository<Page, Guid>>();
    }

    [Fact]
    public async Task Should_Create_Page_With_Given_Values()
    {
        var page = await WithUnitOfWorkAsync(async () =>
        {
            var created = await _pageManager.CreateAsync("Home", "home", "<p>hi</p>", isMarkdown: false);
            return await _pageRepository.InsertAsync(created, autoSave: true);
        });

        page.Title.ShouldBe("Home");
        page.Slug.ShouldBe("home");
        page.Content.ShouldBe("<p>hi</p>");
    }

    [Fact]
    public async Task Should_Reject_Duplicate_Slug()
    {
        await WithUnitOfWorkAsync(async () =>
        {
            var page = await _pageManager.CreateAsync("First", "duplicate-me", "<p>a</p>", isMarkdown: false);
            await _pageRepository.InsertAsync(page, autoSave: true);
        });

        var exception = await Should.ThrowAsync<PageSlugAlreadyExistsException>(
            () => WithUnitOfWorkAsync(() => _pageManager.CreateAsync("Second", "duplicate-me", "<p>b</p>", isMarkdown: false)));

        exception.Code.ShouldBe(CmsErrorCodes.PageSlugAlreadyExists);
    }

    [Fact]
    public async Task Should_Allow_Update_That_Keeps_Its_Own_Slug()
    {
        var id = await WithUnitOfWorkAsync(async () =>
        {
            var page = await _pageManager.CreateAsync("Keep", "keep-slug", "<p>a</p>", isMarkdown: false);
            await _pageRepository.InsertAsync(page, autoSave: true);
            return page.Id;
        });

        // Must not trip the uniqueness check against the page's own row.
        await WithUnitOfWorkAsync(async () =>
        {
            var page = await _pageRepository.GetAsync(id);
            await _pageManager.UpdateAsync(page, "Keep v2", "keep-slug", "<p>b</p>", isMarkdown: false);
            await _pageRepository.UpdateAsync(page, autoSave: true);
        });

        var updated = await WithUnitOfWorkAsync(() => _pageRepository.GetAsync(id));
        updated.Title.ShouldBe("Keep v2");
        updated.Slug.ShouldBe("keep-slug");
    }
}
