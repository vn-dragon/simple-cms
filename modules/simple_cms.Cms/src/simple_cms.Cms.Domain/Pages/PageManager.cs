using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace simple_cms.Cms.Pages;

/// <summary>
/// Owns the rules that span more than one page — currently slug uniqueness, which needs a
/// repository lookup and therefore cannot live on the entity itself.
/// </summary>
public class PageManager : DomainService
{
    protected IRepository<Page, Guid> PageRepository { get; }

    public PageManager(IRepository<Page, Guid> pageRepository)
    {
        PageRepository = pageRepository;
    }

    public async Task<Page> CreateAsync(string title, string slug, string content)
    {
        await EnsureSlugIsAvailableAsync(slug);

        return new Page(GuidGenerator.Create(), title, slug, content, CurrentTenant.Id);
    }

    public async Task UpdateAsync(Page page, string title, string slug, string content)
    {
        if (!string.Equals(page.Slug, slug, StringComparison.Ordinal))
        {
            await EnsureSlugIsAvailableAsync(slug);
        }

        page.SetTitle(title).SetSlug(slug).SetContent(content);
    }

    private async Task EnsureSlugIsAvailableAsync(string slug)
    {
        if (await PageRepository.FindAsync(p => p.Slug == slug) != null)
        {
            throw new PageSlugAlreadyExistsException(slug);
        }
    }
}
