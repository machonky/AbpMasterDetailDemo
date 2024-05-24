using Microsoft.AspNetCore.Mvc;
using MasterDetailDemo.MasterEntities;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;
using System;

namespace MasterDetailDemo.Web.Pages.MasterEntities.Components.DetailEntities;

public class CreateDetailEntityModalModel : MasterDetailDemoPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid MasterId { get; set; }

    [BindProperty]
    public CreateEditDetailEntityViewModel? DetailEntity { get; set; }

    private readonly IMasterEntityAppService masterEntityAppService;

    public CreateDetailEntityModalModel(IMasterEntityAppService masterEntityAppService)
    {
        this.masterEntityAppService = masterEntityAppService;
    }

    public Task OnGetAsync()
    {
        DetailEntity = new CreateEditDetailEntityViewModel
        {};

        return Task.CompletedTask;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await masterEntityAppService.CreateDetailEntityAsync(MasterId,
            ObjectMapper.Map<CreateEditDetailEntityViewModel, CreateUpdateDetailEntityDto>(DetailEntity!));

        return NoContent();
    }
}