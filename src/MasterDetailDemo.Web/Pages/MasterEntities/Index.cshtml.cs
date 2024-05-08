using MasterDetailDemo.MasterEntities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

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

        public Task<PartialViewResult> OnPostDetailsAsync(MasterRowModel masterRow)
        {
            return Task.FromResult(Partial("_DetailPartial", new _DetailPartialModel
            {
                MasterRow = masterRow
            }));
        }
    }
}