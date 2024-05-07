using System;
using Volo.Abp.Application.Dtos;

namespace MasterDetailDemo.MasterEntities;

public class MasterEntityDto : AuditedEntityDto<Guid>
{
    public string Name { get; set; }
    public string? Description { get; set; }
}