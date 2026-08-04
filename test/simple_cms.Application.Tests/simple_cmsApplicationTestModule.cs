using Volo.Abp.Modularity;

namespace simple_cms;

[DependsOn(
    typeof(simple_cmsApplicationModule),
    typeof(simple_cmsDomainTestModule)
)]
public class simple_cmsApplicationTestModule : AbpModule
{

}
