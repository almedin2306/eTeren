using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class ObservationPhotoConfiguration : IEntityTypeConfiguration<ObservationPhoto>
{
    public void Configure(EntityTypeBuilder<ObservationPhoto> builder)
    {
        builder.Property(e => e.Path).HasMaxLength(260);
        builder.HasOne(e => e.Observation).WithMany(o => o.Photos).HasForeignKey(e => e.ObservationId).OnDelete(DeleteBehavior.Cascade);
    }
}
