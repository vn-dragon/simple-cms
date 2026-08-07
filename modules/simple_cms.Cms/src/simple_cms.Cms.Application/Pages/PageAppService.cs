using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace simple_cms.Cms.Pages;

public class PageAppService : ApplicationService, IPageAppService
{
    protected IRepository<Page, Guid> PageRepository { get; }

    protected PageManager PageManager { get; }

    public PageAppService(IRepository<Page, Guid> pageRepository, PageManager pageManager)
    {
        PageRepository = pageRepository;
        PageManager = pageManager;
    }

    /// <summary>Throws ABP's EntityNotFoundException (404) when the id is unknown.</summary>
    public virtual async Task<PageDto> GetAsync(Guid id)
    {
        var page = await PageRepository.GetAsync(id);

        return ObjectMapper.Map<Page, PageDto>(page);
    }

    public virtual async Task<PagedResultDto<PageListDto>> GetListAsync(GetPagesInput input)
    {
        var queryable = await PageRepository.GetQueryableAsync();

        queryable = queryable.WhereIf(
            !input.Filter.IsNullOrWhiteSpace(),
            p => p.Title.Contains(input.Filter!) || p.Slug.Contains(input.Filter!));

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

    public virtual async Task<PageDto> CreateAsync(CreateUpdatePageDto input)
    {
        var page = await PageManager.CreateAsync(input.Title, input.Slug, input.Content);

        await PageRepository.InsertAsync(page, autoSave: true);

        return ObjectMapper.Map<Page, PageDto>(page);
    }

    public virtual async Task<PageDto> UpdateAsync(Guid id, CreateUpdatePageDto input)
    {
        var page = await PageRepository.GetAsync(id);

        await PageManager.UpdateAsync(page, input.Title, input.Slug, input.Content);

        await PageRepository.UpdateAsync(page, autoSave: true);

        return ObjectMapper.Map<Page, PageDto>(page);
    }

    /// <summary>Soft delete: the row stays with IsDeleted = 1 and is filtered out of queries.</summary>
    public virtual async Task DeleteAsync(Guid id)
    {
        await PageRepository.DeleteAsync(id);
    }
}
