using eTeren.Database.Entities;
using eTeren.Model.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class SpeciesConfiguration : IEntityTypeConfiguration<Species>
{
    public void Configure(EntityTypeBuilder<Species> builder)
    {
        builder.Property(e => e.ScientificName).HasMaxLength(ValidationRules.SpeciesNameMaxLength);
        builder.Property(e => e.CommonName).HasMaxLength(ValidationRules.SpeciesNameMaxLength);
        builder.Property(e => e.Description).HasMaxLength(ValidationRules.DescriptionMaxLength);
        builder.HasIndex(e => e.ScientificName).IsUnique();
        builder.HasOne(e => e.Genus).WithMany().HasForeignKey(e => e.GenusId).OnDelete(DeleteBehavior.Restrict);
    }
}
