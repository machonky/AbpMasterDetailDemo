using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using System;
using System.Linq;
using MasterDetailDemo.MasterEntities;
using Volo.Abp.ObjectMapping;

namespace MasterDetailDemo.Web.Pages.MasterEntities.Components.DetailEntities;

public class EditDetailEntityModalModel : MasterDetailDemoPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public CreateEditDetailEntityViewModel DetailEntity { get; set; }

    private readonly IMasterEntityAppService masterEntityAppService;

    public EditDetailEntityModalModel(IMasterEntityAppService masterEntityAppService)
    {
        this.masterEntityAppService = masterEntityAppService;
    }

    public async Task OnGetAsync()
    {
        var detailEntityDto = await masterEntityAppService.GetDetailEntityAsync(Id);
        DetailEntity = ObjectMapper.Map<DetailEntityDto, CreateEditDetailEntityViewModel>(detailEntityDto);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await masterEntityAppService.UpdateDetailEntityAsync(Id,
            ObjectMapper.Map<CreateEditDetailEntityViewModel, CreateUpdateDetailEntityDto>(DetailEntity));

        return NoContent();
    }
}
