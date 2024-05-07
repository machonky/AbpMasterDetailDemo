using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace MasterDetailDemo.MasterEntities;

public class DetailEntityConfiguration : IEntityTypeConfiguration<DetailEntity>
{
    public void Configure(EntityTypeBuilder<DetailEntity> builder)
    {
        builder.HasKey(b => b.Id);
        builder.ConfigureByConvention();
        builder.HasIndex(b => b.TenantId);
    }
}