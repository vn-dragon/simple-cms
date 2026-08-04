using Volo.Abp.Modularity;

namespace simple_cms;

[DependsOn(
    typeof(simple_cmsDomainModule),
    typeof(simple_cmsTestBaseModule)
)]
public class simple_cmsDomainTestModule : AbpModule
{

}
