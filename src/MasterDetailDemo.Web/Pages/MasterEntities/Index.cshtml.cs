using MasterDetailDemo.MasterEntities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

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
    }
}