using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers.Form;

namespace MasterDetailDemo.Web.Pages.MasterEntities;

public class CreateEditMasterEntityViewModel
{
    [Display(Name = "Label:Name")]
    public string Name { get; set; }
    [Display(Name = "Label:Description")]
    public string? Description { get; set; }
}