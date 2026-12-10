using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class PostConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        builder.Property(e => e.Text).HasMaxLength(2000);
        builder.Property(e => e.HiddenReason).HasMaxLength(500);
        builder.HasIndex(e => e.CreatedAt);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Subcategory).WithMany().HasForeignKey(e => e.SubcategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Observation).WithMany().HasForeignKey(e => e.ObservationId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.HiddenBy).WithMany().HasForeignKey(e => e.HiddenById).OnDelete(DeleteBehavior.Restrict);
    }
}
