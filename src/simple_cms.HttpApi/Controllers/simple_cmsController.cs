using simple_cms.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace simple_cms.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class simple_cmsController : AbpControllerBase
{
    protected simple_cmsController()
    {
        LocalizationResource = typeof(simple_cmsResource);
    }
}
