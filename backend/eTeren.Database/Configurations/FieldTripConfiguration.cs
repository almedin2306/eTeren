using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class FieldTripConfiguration : IEntityTypeConfiguration<FieldTrip>
{
    public void Configure(EntityTypeBuilder<FieldTrip> builder)
    {
        builder.Property(e => e.Title).HasMaxLength(100);
        builder.Property(e => e.Description).HasMaxLength(2000);
        builder.Property(e => e.MeetingPointName).HasMaxLength(150);
        builder.Property(e => e.ImagePath).HasMaxLength(260);
        builder.Property(e => e.CancellationReason).HasMaxLength(500);
        builder.HasIndex(e => new { e.Status, e.StartAt });
        builder.HasOne(e => e.Organizer).WithMany().HasForeignKey(e => e.OrganizerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.City).WithMany().HasForeignKey(e => e.CityId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.TripDifficulty).WithMany().HasForeignKey(e => e.TripDifficultyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.CancelledBy).WithMany().HasForeignKey(e => e.CancelledById).OnDelete(DeleteBehavior.Restrict);
    }
}
