using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace simple_cms.Cms.Pages;

/* Mapperly generates these at compile time — matching the host solution's choice of
 * mapper. Only entity -> DTO is mapped; writes go through PageManager and the entity's
 * setters so invariants cannot be bypassed by a mapper. */

[Mapper]
public partial class PageToPageDtoMapper : MapperBase<Page, PageDto>
{
    public override partial PageDto Map(Page source);

    public override partial void Map(Page source, PageDto destination);
}

[Mapper]
public partial class PageToPageListDtoMapper : MapperBase<Page, PageListDto>
{
    public override partial PageListDto Map(Page source);

    public override partial void Map(Page source, PageListDto destination);
}
