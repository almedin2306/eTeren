using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class MlModelConfiguration : IEntityTypeConfiguration<MlModel>
{
    public void Configure(EntityTypeBuilder<MlModel> builder)
    {
        builder.Property(e => e.Version).HasMaxLength(50);
        builder.Property(e => e.Architecture).HasMaxLength(100);
        builder.Property(e => e.FileName).HasMaxLength(260);
        builder.HasIndex(e => e.Version).IsUnique();
        builder.HasIndex(e => e.IsActive).IsUnique().HasFilter("[IsActive] = 1");
    }
}
