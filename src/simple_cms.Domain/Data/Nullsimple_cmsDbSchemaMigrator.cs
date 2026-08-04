using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace simple_cms.Data;

/* This is used if database provider does't define
 * Isimple_cmsDbSchemaMigrator implementation.
 */
public class Nullsimple_cmsDbSchemaMigrator : Isimple_cmsDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
