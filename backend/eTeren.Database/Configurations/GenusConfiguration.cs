using eTeren.Database.Entities;
using eTeren.Model.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class GenusConfiguration : IEntityTypeConfiguration<Genus>
{
    public void Configure(EntityTypeBuilder<Genus> builder)
    {
        builder.Property(e => e.Name).HasMaxLength(ValidationRules.ReferenceNameMaxLength);
        builder.HasIndex(e => new { e.FamilyId, e.Name }).IsUnique();
        builder.HasOne(e => e.Family).WithMany().HasForeignKey(e => e.FamilyId).OnDelete(DeleteBehavior.Restrict);
    }
}
