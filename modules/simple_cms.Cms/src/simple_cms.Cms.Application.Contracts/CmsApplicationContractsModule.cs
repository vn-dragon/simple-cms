using Volo.Abp.Application;
using Volo.Abp.Authorization;
using Volo.Abp.Modularity;

namespace simple_cms.Cms;

[DependsOn(
    typeof(CmsDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationAbstractionsModule)
)]
public class CmsApplicationContractsModule : AbpModule
{
}
