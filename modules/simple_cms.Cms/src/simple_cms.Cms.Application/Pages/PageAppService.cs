using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using simple_cms.Cms.Permissions;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Caching;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace simple_cms.Cms.Pages;

/// <summary>
/// Management API for content entries. Reading through this service requires a permission;
/// only <see cref="GetBySlugAsync"/> is public, because site visitors must be able to read
/// published content without signing in.
/// </summary>
[Authorize(CmsPermissions.Pages.Default)]
public class PageAppService : ApplicationService, IPageAppService
{
    protected IRepository<Page, Guid> PageRepository { get; }

    protected PageManager PageManager { get; }

    /// <summary>Keys are slugs; ABP folds the current tenant into the cache key itself,
    /// so two tenants cannot read each other's cached content.</summary>
    protected IDistributedCache<PageCacheItem, string> PageCache { get; }

    public PageAppService(
        IRepository<Page, Guid> pageRepository,
        PageManager pageManager,
        IDistributedCache<PageCacheItem, string> pageCache)
    {
        PageRepository = pageRepository;
        PageManager = pageManager;
        PageCache = pageCache;
    }

    /// <summary>Throws ABP's EntityNotFoundException (404) when the id is unknown.</summary>
    public virtual async Task<PageDto> GetAsync(Guid id)
    {
        var page = await PageRepository.GetAsync(id);

        return ObjectMapper.Map<Page, PageDto>(page);
    }

    [AllowAnonymous]
    public virtual async Task<PublicPageDto> GetBySlugAsync(string slug)
    {
        var cacheItem = await PageCache.GetOrAddAsync(slug, async () =>
        {
            var page = await PageRepository.FindAsync(p => p.Slug == slug)
                       ?? throw new EntityNotFoundException(typeof(Page), slug);

            return new PageCacheItem
            {
                Id = page.Id,
                Title = page.Title,
                Slug = page.Slug,
                Content = page.Content
            };
        });

        return new PublicPageDto
        {
            Id = cacheItem!.Id,
            Title = cacheItem.Title,
            Slug = cacheItem.Slug,
            Content = cacheItem.Content
        };
    }

    public virtual async Task<PagedResultDto<PageListDto>> GetListAsync(GetPagesInput input)
    {
        var queryable = await PageRepository.GetQueryableAsync();

        /* Lower-cased on both sides: EF Core translates string.Contains to instr() on
         * SQLite, which is case-sensitive, so "About" would otherwise miss "about-us". */
        var filter = input.Filter?.ToLowerInvariant();

        queryable = queryable.WhereIf(
            !filter.IsNullOrWhiteSpace(),
            p => p.Title.ToLower().Contains(filter!) || p.Slug.ToLower().Contains(filter!));

        // Count before paging so the client can render the pager.
        var totalCount = await AsyncExecuter.CountAsync(queryable);

        var pages = await AsyncExecuter.ToListAsync(
            queryable
                .OrderBy(input.Sorting.IsNullOrWhiteSpace() ? nameof(Page.Title) : input.Sorting!)
                .PageBy(input.SkipCount, input.MaxResultCount));

        return new PagedResultDto<PageListDto>(
            totalCount,
            pages.Select(ObjectMapper.Map<Page, PageListDto>).ToList());
    }

    [Authorize(CmsPermissions.Pages.Create)]
    public virtual async Task<PageDto> CreateAsync(CreateUpdatePageDto input)
    {
        var page = await PageManager.CreateAsync(input.Title, input.Slug, input.Content);

        await PageRepository.InsertAsync(page, autoSave: true);

        return ObjectMapper.Map<Page, PageDto>(page);
    }

    [Authorize(CmsPermissions.Pages.Edit)]
    public virtual async Task<PageDto> UpdateAsync(Guid id, CreateUpdatePageDto input)
    {
        var page = await PageRepository.GetAsync(id);
        var previousSlug = page.Slug;

        await PageManager.UpdateAsync(page, input.Title, input.Slug, input.Content);

        await PageRepository.UpdateAsync(page, autoSave: true);

        // Evict both keys: the slug itself may have changed.
        await PageCache.RemoveAsync(previousSlug);
        await PageCache.RemoveAsync(page.Slug);

        return ObjectMapper.Map<Page, PageDto>(page);
    }

    /// <summary>Soft delete: the row stays with IsDeleted = 1 and is filtered out of queries.</summary>
    [Authorize(CmsPermissions.Pages.Delete)]
    public virtual async Task DeleteAsync(Guid id)
    {
        var page = await PageRepository.GetAsync(id);

        await PageRepository.DeleteAsync(page, autoSave: true);

        await PageCache.RemoveAsync(page.Slug);
    }
}
