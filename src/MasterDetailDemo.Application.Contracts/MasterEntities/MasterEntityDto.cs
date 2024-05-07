using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace MasterDetailDemo.MasterEntities;

public class MasterEntityDto : AuditedEntityDto<Guid>
{
    public string Name { get; set; }
    public string? Description { get; set; }

    public ICollection<DetailEntityDto> Details { get; set; } = new List<DetailEntityDto>();
}
