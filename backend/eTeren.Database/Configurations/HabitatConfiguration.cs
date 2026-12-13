using eTeren.Database.Entities;
using eTeren.Model.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class HabitatConfiguration : IEntityTypeConfiguration<Habitat>
{
    public void Configure(EntityTypeBuilder<Habitat> builder)
    {
        builder.Property(e => e.Name).HasMaxLength(ValidationRules.ReferenceNameMaxLength);
        builder.HasIndex(e => e.Name).IsUnique();
    }
}
