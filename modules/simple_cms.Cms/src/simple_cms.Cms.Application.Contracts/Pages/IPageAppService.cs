using System;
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

    Task<PagedResultDto<PageListDto>> GetListAsync(GetPagesInput input);

    Task<PageDto> CreateAsync(CreateUpdatePageDto input);

    Task<PageDto> UpdateAsync(Guid id, CreateUpdatePageDto input);

    Task DeleteAsync(Guid id);
}
