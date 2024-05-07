using Microsoft.AspNetCore.Mvc;
using MasterDetailDemo.MasterEntities;
using System.Threading.Tasks;

namespace MasterDetailDemo.Web.Pages.MasterEntities;

public class CreateMasterEntityModalModel : MasterDetailDemoPageModel
{
    [BindProperty]
    public CreateEditMasterEntityViewModel? MasterEntity { get; set; }

    private readonly IMasterEntityAppService masterEntityAppService;

    public CreateMasterEntityModalModel(IMasterEntityAppService masterEntityAppService)
    {
        this.masterEntityAppService = masterEntityAppService;
    }

    public Task OnGetAsync()
    {
        MasterEntity = new CreateEditMasterEntityViewModel
        { };

        return Task.CompletedTask;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await masterEntityAppService.CreateAsync(
            ObjectMapper.Map<CreateEditMasterEntityViewModel, CreateUpdateMasterEntityDto>(MasterEntity!));

        return NoContent();
    }
}