using System;
using Volo.Abp.Application.Dtos;

namespace MasterDetailDemo.MasterEntities;

public class DetailEntityDto : EntityDto<Guid>
{
    public Guid MasterId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
}