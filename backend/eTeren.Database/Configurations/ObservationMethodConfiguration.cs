using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class ObservationMethodConfiguration : IEntityTypeConfiguration<ObservationMethod>
{
    public void Configure(EntityTypeBuilder<ObservationMethod> builder)
    {
        builder.Property(e => e.Name).HasMaxLength(100);
        builder.HasIndex(e => e.Name).IsUnique();
    }
}
