using MasterDetailDemo.Permissions;

namespace MasterDetailDemo.MasterEntities;

public class MasterEntityPermissions : MasterDetailDemoPermissions
{
    public class MasterEntities
    {
        public const string GroupPrefix = MasterDetailDemoPermissions.GroupName + "." + nameof(MasterEntities);

        public const string Default = GroupPrefix;
        public const string Create = GroupPrefix + "." + nameof(Create);
        public const string Edit = GroupPrefix + "." + nameof(Edit);
        public const string Delete = GroupPrefix + "." + nameof(Delete);

        public class Display
        {
            public const string Default = PermissionPrefix + GroupPrefix;
            public const string Create = PermissionPrefix + MasterEntities.Create;
            public const string Edit = PermissionPrefix + MasterEntities.Edit;
            public const string Delete = PermissionPrefix + MasterEntities.Delete;
        }
    }
}
