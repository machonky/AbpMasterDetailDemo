using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MasterDetailDemo.Web.Pages.MasterEntities
{
    public class _DetailPartialModel : MasterDetailDemoPageModel
    {
        [BindProperty]
        public MasterRowViewModel MasterRow { get; set; }

        public void OnGet()
        {
        }
    }
}
