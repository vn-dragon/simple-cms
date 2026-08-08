namespace simple_cms.Cms.Permissions;

public static class CmsPermissions
{
    public const string GroupName = "Cms";

    public static class Pages
    {
        /// <summary>Required to read pages through the management API.</summary>
        public const string Default = GroupName + ".Pages";

        public const string Create = Default + ".Create";

        public const string Edit = Default + ".Edit";

        public const string Delete = Default + ".Delete";
    }
}
