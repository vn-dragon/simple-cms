using System;
using System.Collections.Generic;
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
/// the public read paths (<see cref="GetBySlugAsync"/>, <see cref="GetHomePageAsync"/>,
/// <see cref="GetNavigationAsync"/>) are anonymous, because site visitors must be able to
/// browse published content without signing in.
/// </summary>
[Authorize(CmsPermissions.Pages.Default)]
public class PageAppService : ApplicationService, IPageAppService
{
    protected IRepository<Page, Guid> PageRepository { get; }

    protected PageManager PageManager { get; }

    /// <summary>Keys are slugs; ABP folds the current tenant into the cache key itself,
    /// so two tenants cannot read each other's cached content.</summary>
    protected IDistributedCache<PageCacheItem, string> PageCache { get; }

    protected IDistributedCache<PageNavigationCacheItem, string> NavigationCache { get; }

    public PageAppService(
        IRepository<Page, Guid> pageRepository,
        PageManager pageManager,
        IDistributedCache<PageCacheItem, string> pageCache,
        IDistributedCache<PageNavigationCacheItem, string> navigationCache)
    {
        PageRepository = pageRepository;
        PageManager = pageManager;
        PageCache = pageCache;
        NavigationCache = navigationCache;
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

            return ToCacheItem(page);
        });

        return ToPublicDto(cacheItem!);
    }

    [AllowAnonymous]
    public virtual async Task<PublicPageDto?> GetHomePageAsync()
    {
        var cacheItem = await PageCache.GetOrAddAsync(PageConsts.HomePageCacheKey, async () =>
        {
            var page = await PageManager.FindHomePageAsync();

            // Null means "no home page configured"; cache an empty marker so the miss is
            // not repeated on every anonymous visit to the site root.
            return page == null ? new PageCacheItem() : ToCacheItem(page);
        });

        return cacheItem == null || cacheItem.Id == Guid.Empty ? null : ToPublicDto(cacheItem);
    }

    [AllowAnonymous]
    public virtual async Task<List<PageNavigationDto>> GetNavigationAsync()
    {
        var cacheItem = await NavigationCache.GetOrAddAsync(PageConsts.NavigationCacheKey, async () =>
        {
            var queryable = await PageRepository.GetQueryableAsync();

            var items = await AsyncExecuter.ToListAsync(
                queryable.OrderBy(p => p.Title)
                    .Select(p => new PageNavigationDto
                    {
                        Id = p.Id,
                        Title = p.Title,
                        Slug = p.Slug,
                        IsHomePage = p.IsHomePage
                    }));

            return new PageNavigationCacheItem { Items = items };
        });

        return cacheItem!.Items;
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
        var page = await PageManager.CreateAsync(input.Title, input.Slug, input.Content, input.IsMarkdown);

        await PageRepository.InsertAsync(page, autoSave: true);

        await InvalidateAsync(page.Slug);

        return ObjectMapper.Map<Page, PageDto>(page);
    }

    [Authorize(CmsPermissions.Pages.Edit)]
    public virtual async Task<PageDto> UpdateAsync(Guid id, CreateUpdatePageDto input)
    {
        var page = await PageRepository.GetAsync(id);
        var previousSlug = page.Slug;

        await PageManager.UpdateAsync(page, input.Title, input.Slug, input.Content, input.IsMarkdown);

        await PageRepository.UpdateAsync(page, autoSave: true);

        // Both keys: the slug itself may have changed.
        await InvalidateAsync(previousSlug, page.Slug);

        return ObjectMapper.Map<Page, PageDto>(page);
    }

    [Authorize(CmsPermissions.Pages.Edit)]
    public virtual async Task SetAsHomePageAsync(Guid id)
    {
        var page = await PageRepository.GetAsync(id);

        var demoted = await PageManager.SetAsHomePageAsync(page);

        if (demoted != null)
        {
            await PageRepository.UpdateAsync(demoted, autoSave: true);
        }

        await PageRepository.UpdateAsync(page, autoSave: true);

        await InvalidateAsync(page.Slug, demoted?.Slug);
    }

    /// <summary>Soft delete: the row stays with IsDeleted = 1 and is filtered out of queries.</summary>
    [Authorize(CmsPermissions.Pages.Delete)]
    public virtual async Task DeleteAsync(Guid id)
    {
        var page = await PageRepository.GetAsync(id);

        await PageRepository.DeleteAsync(page, autoSave: true);

        await InvalidateAsync(page.Slug);
    }

    /// <summary>
    /// Drops the affected slugs plus the home and navigation entries. Navigation and home
    /// are cleared on every write rather than tracked precisely — any edit can change a
    /// menu title, and an over-eager eviction is cheaper than serving stale navigation.
    /// </summary>
    private async Task InvalidateAsync(params string?[] slugs)
    {
        foreach (var slug in slugs.Where(s => !s.IsNullOrWhiteSpace()).Distinct())
        {
            await PageCache.RemoveAsync(slug!);
        }

        await PageCache.RemoveAsync(PageConsts.HomePageCacheKey);
        await NavigationCache.RemoveAsync(PageConsts.NavigationCacheKey);
    }

    private static PageCacheItem ToCacheItem(Page page)
    {
        return new PageCacheItem
        {
            Id = page.Id,
            Title = page.Title,
            Slug = page.Slug,
            Content = page.Content,
            IsMarkdown = page.IsMarkdown
        };
    }

    private static PublicPageDto ToPublicDto(PageCacheItem item)
    {
        return new PublicPageDto
        {
            Id = item.Id,
            Title = item.Title,
            Slug = item.Slug,
            Content = item.Content,
            IsMarkdown = item.IsMarkdown
        };
    }
}
