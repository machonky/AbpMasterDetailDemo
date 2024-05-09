using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace MasterDetailDemo.MasterEntities;

public class MasterEntityConfiguration : IEntityTypeConfiguration<MasterEntity>
{
    public void Configure(EntityTypeBuilder<MasterEntity> builder)
    {
        builder.HasKey(b => b.Id);
        builder.ConfigureByConvention();
        builder.HasIndex(b => b.TenantId);

        builder
            .HasMany(a => a.Details)
            .WithOne(x => x.Master)
            .HasForeignKey(x => x.MasterId);
    }
}
