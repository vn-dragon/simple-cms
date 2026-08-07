using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace simple_cms.Cms;

[DependsOn(
    typeof(CmsDomainSharedModule),
    typeof(AbpDddDomainModule)
)]
public class CmsDomainModule : AbpModule
{
}
