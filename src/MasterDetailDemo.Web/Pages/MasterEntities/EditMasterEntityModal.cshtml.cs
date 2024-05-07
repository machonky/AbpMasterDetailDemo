using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using System;
using System.Linq;
using MasterDetailDemo.MasterEntities;

namespace MasterDetailDemo.Web.Pages.MasterEntities;

public class EditMasterEntityModalModel : MasterDetailDemoPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public CreateEditMasterEntityViewModel MasterEntity { get; set; }

    private readonly IMasterEntityAppService masterEntityAppService;

    public EditMasterEntityModalModel(IMasterEntityAppService masterEntityAppService)
    {
        this.masterEntityAppService = masterEntityAppService;
    }

    public async Task OnGetAsync()
    {
        var masterEntityDto = await masterEntityAppService.GetAsync(Id);
        MasterEntity = ObjectMapper.Map<MasterEntityDto, CreateEditMasterEntityViewModel>(masterEntityDto);

    }

    public async Task<IActionResult> OnPostAsync()
    {
        await masterEntityAppService.UpdateAsync(Id,
            ObjectMapper.Map<CreateEditMasterEntityViewModel, CreateUpdateMasterEntityDto>(MasterEntity));

        return NoContent();
    }
}
