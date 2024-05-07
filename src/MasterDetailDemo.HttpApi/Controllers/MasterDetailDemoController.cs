using MasterDetailDemo.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace MasterDetailDemo.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class MasterDetailDemoController : AbpControllerBase
{
    protected MasterDetailDemoController()
    {
        LocalizationResource = typeof(MasterDetailDemoResource);
    }
}
