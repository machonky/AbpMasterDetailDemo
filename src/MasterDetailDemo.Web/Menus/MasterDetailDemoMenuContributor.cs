using System.Threading.Tasks;
using MasterDetailDemo.Localization;
using MasterDetailDemo.MasterEntities;
using MasterDetailDemo.MultiTenancy;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity.Web.Navigation;
using Volo.Abp.SettingManagement.Web.Navigation;
using Volo.Abp.TenantManagement.Web.Navigation;
using Volo.Abp.UI.Navigation;

namespace MasterDetailDemo.Web.Menus;

public class MasterDetailDemoMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }

    private Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var administration = context.Menu.GetAdministration();
        var l = context.GetLocalizer<MasterDetailDemoResource>();

        context.Menu.Items.Insert(
            0,
            new ApplicationMenuItem(
                MasterDetailDemoMenus.Home,
                l["Menu:Home"],
                "~/",
                icon: "fas fa-home",
                order: 0
            )
        );

        if (MultiTenancyConsts.IsEnabled)
        {
            administration.SetSubItemOrder(TenantManagementMenuNames.GroupName, 1);
        }
        else
        {
            administration.TryRemoveMenuItem(TenantManagementMenuNames.GroupName);
        }

        administration.SetSubItemOrder(IdentityMenuNames.GroupName, 2);
        administration.SetSubItemOrder(SettingManagementMenuNames.GroupName, 3);

        var dataManagementSubMenu = new ApplicationMenuItem(
                "MasterDetailDemo",
                l["Menu:MasterDetailDemo"],
                icon: "fas fa-database");

        var masterEntitiesSubMenu = new ApplicationMenuItem(
            "MasterDetailDemo.MasterEntities",
            l["Menu:MasterEntities"],
            url: "/MasterEntities",
            icon: "fas fa-face-grimace"
        ).RequirePermissions(MasterEntityPermissions.MasterEntities.Default);

        //... Add the new menu to the main collection
        dataManagementSubMenu.AddItem(masterEntitiesSubMenu);

        context.Menu.AddItem(dataManagementSubMenu);

        return Task.CompletedTask;
    }
}
