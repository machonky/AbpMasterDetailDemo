using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;

namespace MasterDetailDemo.MasterEntities;

public class MasterEntityAppService
    : CrudAppService<MasterEntity, MasterEntityDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateMasterEntityDto>
    , IMasterEntityAppService
{
    private readonly IRepository<DetailEntity, Guid> detailRepository;

    public MasterEntityAppService(IRepository<MasterEntity, Guid> repository, IRepository<DetailEntity, Guid> detailRepository)
        : base(repository)
    {
        this.detailRepository = detailRepository;
    }

    public async Task<DetailEntityDto> GetDetailEntityAsync(Guid id)
    {
        await CheckGetPolicyAsync();

        return ObjectMapper.Map<DetailEntity, DetailEntityDto>(await detailRepository.GetAsync(id));
    }

    public async Task<PagedResultDto<DetailEntityDto>> GetDetailEntityListAsync(DetailEntityListRequestDto input)
    {
        await CheckGetListPolicyAsync();

        IQueryable<DetailEntity> queryable = await detailRepository.GetQueryableAsync();
        if (input.MasterId.HasValue) 
        {
            queryable = queryable.Where(d => d.MasterId == input.MasterId.Value);
        }

        queryable = queryable
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount)
            .OrderBy(input.Sorting ?? nameof(DetailEntity.Name));

        var detailRows = await AsyncExecuter.ToListAsync(queryable);

        var count = await detailRepository.GetCountAsync();

        return new PagedResultDto<DetailEntityDto>(count, ObjectMapper.Map<List<DetailEntity>, List<DetailEntityDto>>(detailRows));
    }

    public async Task CreateDetailEntityAsync(Guid masterId, CreateUpdateDetailEntityDto newDetailEntity)
    {
        await CheckCreatePolicyAsync();

        var newEntity = ObjectMapper.Map<CreateUpdateDetailEntityDto, DetailEntity>(newDetailEntity);
        newEntity.MasterId = masterId;
        await detailRepository.InsertAsync(newEntity);
    }

    public async Task DeleteDetailEntityAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        await detailRepository.DeleteAsync(id);
    }

    public async Task UpdateDetailEntityAsync(Guid id, CreateUpdateDetailEntityDto detailUpdateEntity)
    {
        await CheckUpdatePolicyAsync();

        var detailEntity = await detailRepository.GetAsync(id);
        detailUpdateEntity.MasterId = detailEntity.MasterId;
        ObjectMapper.Map(detailUpdateEntity, detailEntity);
    }

    public async override Task<PagedResultDto<MasterEntityDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        await CheckGetListPolicyAsync();

        IQueryable<MasterEntity> queryable = await Repository.GetQueryableAsync();

        queryable = queryable
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount)
            .OrderBy(input.Sorting ?? nameof(MasterEntity.Name));

        var masterRows = await AsyncExecuter.ToListAsync(queryable);

        var count = await Repository.GetCountAsync();

        return new PagedResultDto<MasterEntityDto>(count, ObjectMapper.Map<List<MasterEntity>, List<MasterEntityDto>>(masterRows));
    }
}
