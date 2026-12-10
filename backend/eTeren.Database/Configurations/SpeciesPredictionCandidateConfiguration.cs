using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class SpeciesPredictionCandidateConfiguration : IEntityTypeConfiguration<SpeciesPredictionCandidate>
{
    public void Configure(EntityTypeBuilder<SpeciesPredictionCandidate> builder)
    {
        builder.HasIndex(e => new { e.SpeciesPredictionId, e.Rank }).IsUnique();
        builder.HasOne(e => e.SpeciesPrediction).WithMany(p => p.Candidates).HasForeignKey(e => e.SpeciesPredictionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Species).WithMany().HasForeignKey(e => e.SpeciesId).OnDelete(DeleteBehavior.Restrict);
    }
}
