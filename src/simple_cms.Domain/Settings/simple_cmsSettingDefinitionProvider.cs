using Volo.Abp.Settings;

namespace simple_cms.Settings;

public class simple_cmsSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(simple_cmsSettings.MySetting1));
    }
}
