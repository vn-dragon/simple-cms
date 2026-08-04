using Volo.Abp.Modularity;

namespace simple_cms;

/* Inherit from this class for your domain layer tests. */
public abstract class simple_cmsDomainTestBase<TStartupModule> : simple_cmsTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
