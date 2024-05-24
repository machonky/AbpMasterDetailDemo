using MasterDetailDemo.Web.Pages.MasterEntities.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace MasterDetailDemo.Web.Pages.MasterEntities.Components.DetailEntities;

public class DetailViewComponent : MasterDetailDemoViewComponent
{
    [BindProperty]
    public MasterRowModel MasterRow { get; set; }

    public async Task<IViewComponentResult> InvokeAsync(MasterRowModel masterRow)
    {
        MasterRow = masterRow;
        return View("~/Pages/MasterEntities/Components/DetailEntities/Default.cshtml", this);
    }
}
