using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AspNetCore.ExceptionHandling;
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
        // ABP answers every BusinessException with 403 by default. A taken slug is a
        // conflict, not an authorization failure, so map that code to 409.
        Configure<AbpExceptionHttpStatusCodeOptions>(options =>
        {
            options.Map(CmsErrorCodes.PageSlugAlreadyExists, HttpStatusCode.Conflict);
        });

        Configure<AbpAspNetCoreMvcOptions>(options =>
        {
            options.ConventionalControllers.Create(typeof(CmsApplicationModule).Assembly, opts =>
            {
                opts.RootPath = "cms";
            });
        });
    }
}
