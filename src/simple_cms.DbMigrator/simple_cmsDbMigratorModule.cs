using simple_cms.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace simple_cms.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(simple_cmsEntityFrameworkCoreModule),
    typeof(simple_cmsApplicationContractsModule)
)]
public class simple_cmsDbMigratorModule : AbpModule
{
}
