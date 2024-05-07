using System;
using Volo.Abp.Application.Dtos;

namespace MasterDetailDemo.MasterEntities;

public class DetailEntityDto : EntityDto<Guid>
{
    public string Name { get; set; }
    public string? Description { get; set; }
}