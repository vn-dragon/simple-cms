using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace simple_cms.Cms.EntityFrameworkCore;

[DependsOn(
    typeof(CmsDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class CmsEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        /* No UseSqlite() here on purpose: the host application owns the DBMS choice
         * and configures it globally on AbpDbContextOptions. */
        context.Services.AddAbpDbContext<CmsDbContext>(options =>
        {
            options.AddDefaultRepositories(includeAllEntities: true);
        });
    }
}
