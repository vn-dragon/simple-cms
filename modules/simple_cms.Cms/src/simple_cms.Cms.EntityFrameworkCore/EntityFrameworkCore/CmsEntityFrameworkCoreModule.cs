using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;
using Volo.Abp.Uow;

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

    /// <summary>
    /// The plug-in applies its own migrations. The host's DbMigrator cannot do it: it has no
    /// reference to this assembly, which is the whole point of shipping the feature as a
    /// plug-in. Trade-off noted in the README — with several host instances this should move
    /// to a migration step that runs once, not on every application start.
    /// </summary>
    public override async Task OnApplicationInitializationAsync(ApplicationInitializationContext context)
    {
        using var scope = context.ServiceProvider.CreateScope();
        var unitOfWorkManager = scope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>();

        using var uow = unitOfWorkManager.Begin(requiresNew: true, isTransactional: false);

        var dbContext = await scope.ServiceProvider
            .GetRequiredService<IDbContextProvider<CmsDbContext>>()
            .GetDbContextAsync();

        await dbContext.Database.MigrateAsync();

        await uow.CompleteAsync();
    }
}
