using MasterDetailDemo.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace MasterDetailDemo.Web.Pages;

/* Inherit your PageModel classes from this class.
 */
public abstract class MasterDetailDemoPageModel : AbpPageModel
{
    protected MasterDetailDemoPageModel()
    {
        LocalizationResourceType = typeof(MasterDetailDemoResource);
    }
}
