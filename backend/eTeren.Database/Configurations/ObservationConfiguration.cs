using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class ObservationConfiguration : IEntityTypeConfiguration<Observation>
{
    public void Configure(EntityTypeBuilder<Observation> builder)
    {
        builder.Property(e => e.Notes).HasMaxLength(500);
        builder.Property(e => e.RejectionReason).HasMaxLength(500);
        builder.HasIndex(e => new { e.UserId, e.ObservedAt });
        builder.HasIndex(e => new { e.Status, e.ObservedAt });
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Species).WithMany().HasForeignKey(e => e.SpeciesId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Subcategory).WithMany().HasForeignKey(e => e.SubcategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.City).WithMany().HasForeignKey(e => e.CityId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Sex).WithMany().HasForeignKey(e => e.SexId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.LifeStage).WithMany().HasForeignKey(e => e.LifeStageId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.ObservationMethod).WithMany().HasForeignKey(e => e.ObservationMethodId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Habitat).WithMany().HasForeignKey(e => e.HabitatId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.FieldSession).WithMany(s => s.Observations).HasForeignKey(e => e.FieldSessionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.ReviewedBy).WithMany().HasForeignKey(e => e.ReviewedById).OnDelete(DeleteBehavior.Restrict);
    }
}
