using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class IdentificationConfiguration : IEntityTypeConfiguration<Identification>
{
    public void Configure(EntityTypeBuilder<Identification> builder)
    {
        builder.Property(e => e.Comment).HasMaxLength(500);
        builder.HasIndex(e => new { e.ObservationId, e.UserId }).IsUnique();
        builder.HasOne(e => e.Observation).WithMany(o => o.Identifications).HasForeignKey(e => e.ObservationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Species).WithMany().HasForeignKey(e => e.SpeciesId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.SpeciesPrediction).WithMany().HasForeignKey(e => e.SpeciesPredictionId).OnDelete(DeleteBehavior.Restrict);
    }
}
