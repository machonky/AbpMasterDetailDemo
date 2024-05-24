using MasterDetailDemo.MasterEntities;
using MasterDetailDemo.Web.Pages.MasterEntities.Components.DetailEntities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.SettingManagement.Web.Pages.SettingManagement;

namespace MasterDetailDemo.Web.Pages.MasterEntities
{
    public class IndexModel : MasterDetailDemoPageModel
    {
        private readonly IMasterEntityAppService masterEntityAppService;
        private readonly ILogger<IndexModel> logger;

        public IndexModel(IMasterEntityAppService masterEntityAppService, ILogger<IndexModel> logger)
        {
            this.masterEntityAppService = masterEntityAppService;
            this.logger = logger;
        }

        public void OnGet()
        {
        }

        public virtual async Task<IActionResult> OnPostDetailsAsync(MasterRowModel masterRow)
        {
            return ViewComponent(typeof(DetailViewComponent), masterRow);
        }
    }
}