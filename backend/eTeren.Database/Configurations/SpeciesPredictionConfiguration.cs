using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class SpeciesPredictionConfiguration : IEntityTypeConfiguration<SpeciesPrediction>
{
    public void Configure(EntityTypeBuilder<SpeciesPrediction> builder)
    {
        builder.Property(e => e.ImagePath).HasMaxLength(260);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Observation).WithMany().HasForeignKey(e => e.ObservationId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.MlModel).WithMany().HasForeignKey(e => e.MlModelId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.AcceptedSpecies).WithMany().HasForeignKey(e => e.AcceptedSpeciesId).OnDelete(DeleteBehavior.Restrict);
    }
}
