using System;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;

namespace simple_cms.Cms.Pages;

/// <summary>
/// Seeds a small but realistic site so a fresh clone has something to look at: a home page,
/// two content pages and one Markdown page that exercises the alternative render path.
///
/// Runs per tenant (the migrator calls it once for the host and once per tenant) and only
/// when that tenant has no pages, so it never overwrites real content.
/// </summary>
public class CmsDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IRepository<Page, Guid> _pageRepository;
    private readonly PageManager _pageManager;
    private readonly ICurrentTenant _currentTenant;

    public CmsDataSeedContributor(
        IRepository<Page, Guid> pageRepository,
        PageManager pageManager,
        ICurrentTenant currentTenant)
    {
        _pageRepository = pageRepository;
        _pageManager = pageManager;
        _currentTenant = currentTenant;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        using (_currentTenant.Change(context?.TenantId))
        {
            if (await _pageRepository.GetCountAsync() > 0)
            {
                return;
            }

            var welcome = await CreateAsync("Welcome", "welcome", WelcomeHtml, isMarkdown: false);
            await CreateAsync("About Us", "about-us", AboutHtml, isMarkdown: false);
            await CreateAsync("Services", "services", ServicesHtml, isMarkdown: false);
            await CreateAsync("Getting Started", "getting-started", GettingStartedMarkdown, isMarkdown: true);
            await CreateAsync("Contact", "contact", ContactHtml, isMarkdown: false);

            await _pageManager.SetAsHomePageAsync(welcome);
            await _pageRepository.UpdateAsync(welcome, autoSave: true);
        }
    }

    private async Task<Page> CreateAsync(string title, string slug, string content, bool isMarkdown)
    {
        var page = await _pageManager.CreateAsync(title, slug, content, isMarkdown);

        return await _pageRepository.InsertAsync(page, autoSave: true);
    }

    private const string WelcomeHtml = """
        <p class="lead">This site is powered by a CMS module that is loaded into the
        application at runtime as an ABP plug-in.</p>
        <p>Every page you can reach from the <strong>Content</strong> menu is a database
        record. Editors create them under <em>Pages</em>, choose whether the body is rich
        text or Markdown, upload images into the body, and promote any entry to be the
        home page &mdash; which is exactly what happened to this one.</p>
        <h3>What you are looking at</h3>
        <ul>
          <li>Content is served from a distributed cache and refreshed whenever it changes.</li>
          <li>Each tenant sees only its own pages, including its own cached copies.</li>
          <li>Deleting a page is a soft delete, so nothing is lost by accident.</li>
        </ul>
        """;

    private const string AboutHtml = """
        <p class="lead">We build content-driven applications on the ABP Framework.</p>
        <p>This page exists to show how ordinary editorial content behaves in the system.
        It is stored as HTML, written in the WYSIWYG editor, and rendered through a
        sanitising pipeline before it reaches the browser.</p>
        <h3>How we work</h3>
        <p>Small, reviewable increments. Every change is validated before the next one
        starts, and the domain rules live in the domain layer rather than in the UI.</p>
        <blockquote class="blockquote">
          <p>A page is a record, not a file. That is what makes it manageable.</p>
        </blockquote>
        """;

    private const string ServicesHtml = """
        <p class="lead">What the module offers out of the box.</p>
        <h3>Authoring</h3>
        <p>A rich-text editor with image upload, plus a Markdown mode for technical
        content. Slugs are validated and must be unique within a tenant.</p>
        <h3>Delivery</h3>
        <p>Published pages are readable without signing in, served from cache, and listed
        in the site navigation automatically.</p>
        <h3>Governance</h3>
        <p>Create, edit and delete are separate permissions. Every change records who made
        it and when.</p>
        """;

    private const string GettingStartedMarkdown = """
        This page is stored as **Markdown** rather than HTML, so it exercises the other
        rendering path.

        ## Creating your first page

        1. Open **Pages** from the left-hand menu.
        2. Click **New page** and give it a title.
        3. Pick a slug — lower-case words separated by hyphens, such as `release-notes`.
        4. Write the body, then press **Save**.

        ## Choosing a format

        | Format   | Good for                          |
        | -------- | --------------------------------- |
        | Rich text| Marketing and editorial pages      |
        | Markdown | Documentation and release notes    |

        > Toggle *Content is Markdown* on the form to switch between them.

        ## Making a page the home page

        Use **Set as home** in the page list. Only one entry can hold that flag, so
        promoting a new page automatically demotes the previous one.
        """;

    private const string ContactHtml = """
        <p class="lead">How to reach us.</p>
        <p>This page is a placeholder for whatever contact details a real site would
        publish &mdash; an address, a phone number, or an enquiry form.</p>
        <ul>
          <li><strong>Email:</strong> hello@example.com</li>
          <li><strong>Hours:</strong> Monday to Friday, 9:00&ndash;17:00</li>
        </ul>
        <p>Edit this page under <em>Pages</em> to replace it with the real thing.</p>
        """;
}
