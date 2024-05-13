using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MasterDetailDemo.MasterEntities;

public interface IMasterEntityAppService
    : ICrudAppService<MasterEntityDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateMasterEntityDto>
{
    Task<DetailEntityDto> GetDetailEntityAsync(Guid id);
    Task<PagedResultDto<DetailEntityDto>> GetDetailEntityListAsync(DetailEntityListRequestDto detailListRequest);
    Task CreateDetailEntityAsync(Guid masterId, CreateUpdateDetailEntityDto newDetailEntity);
    Task UpdateDetailEntityAsync(Guid id, CreateUpdateDetailEntityDto detailEntity);
    Task DeleteDetailEntityAsync(Guid id);
}
