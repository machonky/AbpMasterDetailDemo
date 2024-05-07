using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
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

    public async override Task<PagedResultDto<MasterEntityDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        IQueryable<MasterEntity> queryable = await Repository
            .WithDetailsAsync(x => x.Details);

        queryable = queryable
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount)
            .OrderBy(input.Sorting ?? nameof(MasterEntity.Name));

        var masterRows = await AsyncExecuter.ToListAsync(queryable);

        var count = await Repository.GetCountAsync();

        return new PagedResultDto<MasterEntityDto>(count, ObjectMapper.Map<List<MasterEntity>, List<MasterEntityDto>>(masterRows));
    }

}