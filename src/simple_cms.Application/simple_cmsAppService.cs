using simple_cms.Localization;
using Volo.Abp.Application.Services;

namespace simple_cms;

/* Inherit your application services from this class.
 */
public abstract class simple_cmsAppService : ApplicationService
{
    protected simple_cmsAppService()
    {
        LocalizationResource = typeof(simple_cmsResource);
    }
}
