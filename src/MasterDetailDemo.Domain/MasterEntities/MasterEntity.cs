using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MasterDetailDemo.MasterEntities;

public class MasterEntity : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public MasterEntity(Guid id) : base(id) 
    { }

    protected MasterEntity() 
    { }

    public Guid? TenantId { get; set; }
    public virtual string Name { get; set; }
    public virtual string? Description { get; set; }

    public ICollection<DetailEntity> Details { get; set; } = new List<DetailEntity>();

}
