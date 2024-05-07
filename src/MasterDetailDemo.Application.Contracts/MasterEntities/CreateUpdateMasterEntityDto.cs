using System;
using System.ComponentModel.DataAnnotations;

namespace MasterDetailDemo.MasterEntities;

public class CreateUpdateMasterEntityDto
{
    public string Name { get; set; }
    public string? Description { get; set; }
}
