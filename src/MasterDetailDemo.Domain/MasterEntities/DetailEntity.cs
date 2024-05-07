using System;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MasterDetailDemo.MasterEntities;

public class DetailEntity : Entity<Guid>, IMultiTenant
{
    public DetailEntity(Guid id) : base(id)
    { }

    protected DetailEntity()
    { }

    public Guid? TenantId { get; set; }

    public Guid MasterId { get; set; }

    public MasterEntity MasterEntity { get; set; }

    public virtual string Name { get; set; }
    public virtual string? Description { get; set; }
}