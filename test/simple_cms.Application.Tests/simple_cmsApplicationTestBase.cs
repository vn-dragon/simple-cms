using Volo.Abp.Modularity;

namespace simple_cms;

public abstract class simple_cmsApplicationTestBase<TStartupModule> : simple_cmsTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
