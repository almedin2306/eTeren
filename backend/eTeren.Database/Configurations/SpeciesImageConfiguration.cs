using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class SpeciesImageConfiguration : IEntityTypeConfiguration<SpeciesImage>
{
    public void Configure(EntityTypeBuilder<SpeciesImage> builder)
    {
        builder.Property(e => e.Path).HasMaxLength(260);
        builder.HasIndex(e => e.SpeciesId);
        builder.HasIndex(e => e.SpeciesId, "IX_SpeciesImages_MainPerSpecies").IsUnique().HasFilter("[IsMain] = 1");
        builder.HasOne(e => e.Species).WithMany(s => s.Images).HasForeignKey(e => e.SpeciesId).OnDelete(DeleteBehavior.Cascade);
    }
}
