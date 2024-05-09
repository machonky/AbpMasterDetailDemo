using System;

namespace MasterDetailDemo.MasterEntities;

public class CreateUpdateDetailEntityDto
{
    public Guid MasterId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
}