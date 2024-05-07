using MasterDetailDemo.Permissions;
using Volo.Abp.Authorization.Permissions;

namespace MasterDetailDemo.MasterEntities;

public class MasterEntityPermissionDefinitionProvider : MasterDetailDemoPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var groupPermission = context.AddGroup(MasterEntityPermissions.MasterEntities.Default, L(MasterEntityPermissions.MasterEntities.Display.Default))
            .AddPermission(MasterEntityPermissions.MasterEntities.Default, L(MasterEntityPermissions.MasterEntities.Display.Default));

        groupPermission.AddChild(MasterEntityPermissions.MasterEntities.Create, L(MasterEntityPermissions.MasterEntities.Display.Create));
        groupPermission.AddChild(MasterEntityPermissions.MasterEntities.Edit, L(MasterEntityPermissions.MasterEntities.Display.Edit));
        groupPermission.AddChild(MasterEntityPermissions.MasterEntities.Delete, L(MasterEntityPermissions.MasterEntities.Display.Delete));
    }
}