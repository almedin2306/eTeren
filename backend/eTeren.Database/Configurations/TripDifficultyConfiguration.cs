using eTeren.Database.Entities;
using eTeren.Model.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class TripDifficultyConfiguration : IEntityTypeConfiguration<TripDifficulty>
{
    public void Configure(EntityTypeBuilder<TripDifficulty> builder)
    {
        builder.Property(e => e.Name).HasMaxLength(ValidationRules.ReferenceNameMaxLength);
        builder.HasIndex(e => e.Name).IsUnique();
    }
}
