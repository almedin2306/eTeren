using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class SpeciesConfiguration : IEntityTypeConfiguration<Species>
{
    public void Configure(EntityTypeBuilder<Species> builder)
    {
        builder.Property(e => e.ScientificName).HasMaxLength(150);
        builder.Property(e => e.CommonName).HasMaxLength(150);
        builder.Property(e => e.Description).HasMaxLength(2000);
        builder.HasIndex(e => e.ScientificName).IsUnique();
        builder.HasOne(e => e.Genus).WithMany().HasForeignKey(e => e.GenusId).OnDelete(DeleteBehavior.Restrict);
    }
}
