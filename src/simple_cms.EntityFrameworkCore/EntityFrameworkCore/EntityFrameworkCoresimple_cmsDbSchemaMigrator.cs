using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using simple_cms.Data;
using Volo.Abp.DependencyInjection;

namespace simple_cms.EntityFrameworkCore;

public class EntityFrameworkCoresimple_cmsDbSchemaMigrator
    : Isimple_cmsDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoresimple_cmsDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the simple_cmsDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<simple_cmsDbContext>()
            .Database
            .MigrateAsync();
    }
}
