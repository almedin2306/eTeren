using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class LifeStageConfiguration : IEntityTypeConfiguration<LifeStage>
{
    public void Configure(EntityTypeBuilder<LifeStage> builder)
    {
        builder.Property(e => e.Name).HasMaxLength(100);
        builder.HasIndex(e => e.Name).IsUnique();
    }
}
