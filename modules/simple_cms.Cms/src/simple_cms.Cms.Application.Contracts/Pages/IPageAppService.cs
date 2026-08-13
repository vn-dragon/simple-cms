using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace simple_cms.Cms.Pages;

public interface IPageAppService : IApplicationService
{
    Task<PageDto> GetAsync(Guid id);

    /// <summary>
    /// Public read path used to render a page on the site. Served from the distributed
    /// cache and open to anonymous visitors, unlike the management methods.
    /// </summary>
    Task<PublicPageDto> GetBySlugAsync(string slug);

    /// <summary>The entry flagged as home page, or null when none is flagged. Public.</summary>
    Task<PublicPageDto?> GetHomePageAsync();

    /// <summary>Menu entries for the site navigation. Public and cached.</summary>
    Task<List<PageNavigationDto>> GetNavigationAsync();

    Task<PagedResultDto<PageListDto>> GetListAsync(GetPagesInput input);

    Task<PageDto> CreateAsync(CreateUpdatePageDto input);

    Task<PageDto> UpdateAsync(Guid id, CreateUpdatePageDto input);

    /// <summary>Promotes this page to home page, demoting any previous one.</summary>
    Task SetAsHomePageAsync(Guid id);

    Task DeleteAsync(Guid id);
}
