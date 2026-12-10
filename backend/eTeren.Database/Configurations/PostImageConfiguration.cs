using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class PostImageConfiguration : IEntityTypeConfiguration<PostImage>
{
    public void Configure(EntityTypeBuilder<PostImage> builder)
    {
        builder.Property(e => e.Path).HasMaxLength(260);
        builder.HasOne(e => e.Post).WithMany(p => p.Images).HasForeignKey(e => e.PostId).OnDelete(DeleteBehavior.Cascade);
    }
}
