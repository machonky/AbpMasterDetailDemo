using System;
using System.ComponentModel.DataAnnotations;

namespace MasterDetailDemo.Web.Pages.MasterEntities.Components.DetailEntities;

public class CreateEditDetailEntityViewModel
{
    [Display(Name = "Label:Name")]
    public string Name { get; set; }
    [Display(Name = "Label:Description")]
    public string? Description { get; set; }
}