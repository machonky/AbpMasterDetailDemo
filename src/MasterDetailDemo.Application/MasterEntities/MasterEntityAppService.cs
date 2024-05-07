using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MasterDetailDemo.MasterEntities;

public class MasterEntityAppService
    : CrudAppService<MasterEntity, MasterEntityDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateMasterEntityDto>
    , IMasterEntityAppService
{

    public MasterEntityAppService(IRepository<MasterEntity, Guid> repository)
        : base(repository)
    { }

}