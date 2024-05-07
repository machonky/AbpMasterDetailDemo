using MasterDetailDemo.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace MasterDetailDemo.Permissions;

public class MasterDetailDemoPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(MasterDetailDemoPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(MasterDetailDemoPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    protected static LocalizableString L(string name)
    {
        return LocalizableString.Create<MasterDetailDemoResource>(name);
    }
}
