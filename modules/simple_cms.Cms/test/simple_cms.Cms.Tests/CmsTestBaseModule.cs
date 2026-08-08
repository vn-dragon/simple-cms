using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using simple_cms.Cms.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Authorization;
using Volo.Abp.Autofac;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Sqlite;
using Volo.Abp.Modularity;
using Volo.Abp.Testing;

namespace simple_cms.Cms;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpTestBaseModule),
    typeof(AbpAuthorizationModule),
    typeof(CmsApplicationModule),
    typeof(CmsEntityFrameworkCoreModule)
)]
public class CmsTestBaseModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // Permission enforcement is verified over HTTP; these tests target behaviour.
        context.Services.AddAlwaysAllowAuthorization();

        ConfigureInMemorySqlite(context.Services);
    }

    /// <summary>
    /// A single in-memory SQLite connection shared by every DbContext in the test app.
    /// The database lives only as long as the connection stays open, which is why
    /// AbpUnitTestSqliteConnection suppresses Dispose.
    /// </summary>
    private static void ConfigureInMemorySqlite(IServiceCollection services)
    {
        var connection = CreateDatabaseAndGetConnection();

        services.Configure<AbpDbContextOptions>(options =>
        {
            options.Configure(ctx => ctx.DbContextOptions.UseSqlite(connection));
        });
    }

    private static SqliteConnection CreateDatabaseAndGetConnection()
    {
        var connection = new AbpUnitTestSqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<CmsDbContext>()
            .UseSqlite(connection)
            .Options;

        using (var context = new CmsDbContext(options))
        {
            context.GetService<IRelationalDatabaseCreator>().CreateTables();
        }

        return connection;
    }
}
