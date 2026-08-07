using Volo.Abp.Application;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;

namespace simple_cms.Cms;

[DependsOn(
    typeof(CmsDomainModule),
    typeof(CmsApplicationContractsModule),
    typeof(AbpDddApplicationModule),
    typeof(AbpMapperlyModule)
)]
public class CmsApplicationModule : AbpModule
{
}
