using Microsoft.Extensions.Localization;
using simple_cms.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace simple_cms;

[Dependency(ReplaceServices = true)]
public class simple_cmsBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<simple_cmsResource> _localizer;

    public simple_cmsBrandingProvider(IStringLocalizer<simple_cmsResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
