using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Modularity;
using simple_cms.Cms.EntityFrameworkCore;

namespace simple_cms.Cms;

/// <summary>
/// Composition root of the CMS plug-in. The host discovers this module in the
/// plugins folder; every other CMS layer is pulled in through [DependsOn].
/// </summary>
[DependsOn(
    typeof(CmsApplicationModule),
    typeof(CmsEntityFrameworkCoreModule),
    typeof(AbpAspNetCoreMvcModule)
)]
public class CmsHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(CmsHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpAspNetCoreMvcOptions>(options =>
        {
            options.ConventionalControllers.Create(typeof(CmsApplicationModule).Assembly, opts =>
            {
                opts.RootPath = "cms";
            });
        });
    }
}
