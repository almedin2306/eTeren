using eTeren.Database.Entities;
using eTeren.Model.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class FamilyConfiguration : IEntityTypeConfiguration<Family>
{
    public void Configure(EntityTypeBuilder<Family> builder)
    {
        builder.Property(e => e.Name).HasMaxLength(ValidationRules.ReferenceNameMaxLength);
        builder.HasIndex(e => new { e.SubcategoryId, e.Name }).IsUnique();
        builder.HasOne(e => e.Subcategory).WithMany().HasForeignKey(e => e.SubcategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}
