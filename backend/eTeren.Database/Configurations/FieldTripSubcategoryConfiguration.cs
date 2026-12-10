using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class FieldTripSubcategoryConfiguration : IEntityTypeConfiguration<FieldTripSubcategory>
{
    public void Configure(EntityTypeBuilder<FieldTripSubcategory> builder)
    {
        builder.HasIndex(e => new { e.FieldTripId, e.SubcategoryId }).IsUnique();
        builder.HasOne(e => e.FieldTrip).WithMany(t => t.Subcategories).HasForeignKey(e => e.FieldTripId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Subcategory).WithMany().HasForeignKey(e => e.SubcategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}
