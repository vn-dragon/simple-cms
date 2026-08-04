using simple_cms.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace simple_cms.Permissions;

public class simple_cmsPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(simple_cmsPermissions.GroupName);

        //Define your own permissions here. Example:
        //myGroup.AddPermission(simple_cmsPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<simple_cmsResource>(name);
    }
}
