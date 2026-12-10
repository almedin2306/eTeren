using eTeren.Database.Entities;
using eTeren.Model.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class FieldTripRegistrationConfiguration : IEntityTypeConfiguration<FieldTripRegistration>
{
    // One active (pending or confirmed) registration per user and trip; cancelled or rejected ones may be followed by a new one.
    private static readonly string ActiveFilter =
        $"[Status] IN ({(int)RegistrationStatus.Pending}, {(int)RegistrationStatus.Confirmed})";

    public void Configure(EntityTypeBuilder<FieldTripRegistration> builder)
    {
        builder.Property(e => e.Note).HasMaxLength(500);
        builder.Property(e => e.RejectionReason).HasMaxLength(500);
        builder.HasIndex(e => e.FieldTripId);
        builder.HasIndex(e => new { e.FieldTripId, e.UserId }, "IX_FieldTripRegistrations_ActivePerTripAndUser")
            .IsUnique()
            .HasFilter(ActiveFilter);
        builder.HasOne(e => e.FieldTrip).WithMany(t => t.Registrations).HasForeignKey(e => e.FieldTripId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.DecidedBy).WithMany().HasForeignKey(e => e.DecidedById).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.CancelledBy).WithMany().HasForeignKey(e => e.CancelledById).OnDelete(DeleteBehavior.Restrict);
    }
}
