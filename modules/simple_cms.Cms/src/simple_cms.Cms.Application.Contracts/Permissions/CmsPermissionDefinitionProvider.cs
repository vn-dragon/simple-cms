using simple_cms.Cms.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace simple_cms.Cms.Permissions;

public class CmsPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var cmsGroup = context.AddGroup(CmsPermissions.GroupName, L("Permission:Cms"));

        /* Both sides: the host manages its own pages and every tenant manages theirs.
         * Create/Edit/Delete hang off the read permission, so granting a child implies
         * the parent in ABP's permission UI. */
        var pages = cmsGroup.AddPermission(CmsPermissions.Pages.Default, L("Permission:Pages"));
        pages.AddChild(CmsPermissions.Pages.Create, L("Permission:Pages.Create"));
        pages.AddChild(CmsPermissions.Pages.Edit, L("Permission:Pages.Edit"));
        pages.AddChild(CmsPermissions.Pages.Delete, L("Permission:Pages.Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<CmsResource>(name);
    }
}
