using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class VerificationRequestConfiguration : IEntityTypeConfiguration<VerificationRequest>
{
    public void Configure(EntityTypeBuilder<VerificationRequest> builder)
    {
        builder.Property(e => e.TitleText).HasMaxLength(50);
        builder.Property(e => e.ProofFilePath).HasMaxLength(260);
        builder.Property(e => e.RejectionReason).HasMaxLength(500);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Occupation).WithMany().HasForeignKey(e => e.OccupationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.DecidedBy).WithMany().HasForeignKey(e => e.DecidedById).OnDelete(DeleteBehavior.Restrict);
    }
}
