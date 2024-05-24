using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.SettingManagement.Web;

namespace MasterDetailDemo.Web.Pages.MasterEntities.Components;

public abstract class MasterDetailDemoViewComponent : AbpViewComponent
{
    protected MasterDetailDemoViewComponent() 
    {
        ObjectMapperContext = typeof(MasterDetailDemoWebModule);
    }
}
