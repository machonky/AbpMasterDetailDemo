using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MasterDetailDemo.MasterEntities;

public interface IMasterEntityAppService
    : ICrudAppService<MasterEntityDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateMasterEntityDto>
{
}