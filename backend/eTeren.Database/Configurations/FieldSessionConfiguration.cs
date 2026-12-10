using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class FieldSessionConfiguration : IEntityTypeConfiguration<FieldSession>
{
    public void Configure(EntityTypeBuilder<FieldSession> builder)
    {
        builder.Property(e => e.Name).HasMaxLength(100);
        builder.Property(e => e.PlaceName).HasMaxLength(100);
        builder.Property(e => e.ConditionsNotes).HasMaxLength(1000);
        builder.HasIndex(e => e.UserId);
        builder.HasIndex(e => e.UserId, "IX_FieldSessions_ActivePerUser").IsUnique().HasFilter("[EndedAt] IS NULL");
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.FieldTrip).WithMany().HasForeignKey(e => e.FieldTripId).OnDelete(DeleteBehavior.Restrict);
    }
}
