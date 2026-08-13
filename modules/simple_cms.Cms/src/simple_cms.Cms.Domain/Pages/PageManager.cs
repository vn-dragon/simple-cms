using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace simple_cms.Cms.Pages;

/// <summary>
/// Owns the rules that span more than one page — slug uniqueness and home-page
/// exclusivity — because both need to look at rows other than the one being changed.
/// </summary>
public class PageManager : DomainService
{
    protected IRepository<Page, Guid> PageRepository { get; }

    public PageManager(IRepository<Page, Guid> pageRepository)
    {
        PageRepository = pageRepository;
    }

    public async Task<Page> CreateAsync(string title, string slug, string content, bool isMarkdown)
    {
        await EnsureSlugIsAvailableAsync(slug);

        return new Page(GuidGenerator.Create(), title, slug, content, isMarkdown, CurrentTenant.Id);
    }

    public async Task UpdateAsync(Page page, string title, string slug, string content, bool isMarkdown)
    {
        if (!string.Equals(page.Slug, slug, StringComparison.Ordinal))
        {
            await EnsureSlugIsAvailableAsync(slug);
        }

        page.SetTitle(title).SetSlug(slug).SetContent(content).SetIsMarkdown(isMarkdown);
    }

    /// <summary>
    /// Promotes a page to home page and demotes whichever page held the flag.
    /// </summary>
    /// <returns>
    /// The previously promoted page so the caller can persist it, or null if there was none.
    /// Returning it keeps this method free of persistence concerns.
    /// </returns>
    public async Task<Page?> SetAsHomePageAsync(Page page)
    {
        var previous = await PageRepository.FindAsync(p => p.IsHomePage && p.Id != page.Id);

        previous?.SetHomePage(false);
        page.SetHomePage(true);

        return previous;
    }

    public Task<Page?> FindHomePageAsync()
    {
        return PageRepository.FindAsync(p => p.IsHomePage);
    }

    private async Task EnsureSlugIsAvailableAsync(string slug)
    {
        if (await PageRepository.FindAsync(p => p.Slug == slug) != null)
        {
            throw new PageSlugAlreadyExistsException(slug);
        }
    }
}
