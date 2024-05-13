using System;
using Volo.Abp.Application.Dtos;

namespace MasterDetailDemo.MasterEntities;

public class DetailEntityListRequestDto : PagedAndSortedResultRequestDto
{
    public Guid? MasterId { get; set; }
}