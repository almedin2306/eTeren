using eTeren.Database.Entities;
using eTeren.Model.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(e => e.FirstName).HasMaxLength(ValidationRules.NameMaxLength);
        builder.Property(e => e.LastName).HasMaxLength(ValidationRules.NameMaxLength);
        builder.Property(e => e.Username).HasMaxLength(ValidationRules.UsernameMaxLength);
        builder.Property(e => e.Email).HasMaxLength(ValidationRules.EmailMaxLength);
        builder.Property(e => e.Phone).HasMaxLength(30);
        builder.Property(e => e.PasswordHash).HasMaxLength(100);
        builder.Property(e => e.ProfileImagePath).HasMaxLength(260);
        builder.Property(e => e.Title).HasMaxLength(50);
        builder.HasIndex(e => e.Username).IsUnique();
        builder.HasIndex(e => e.Email).IsUnique();
        builder.HasOne(e => e.City).WithMany().HasForeignKey(e => e.CityId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Occupation).WithMany().HasForeignKey(e => e.OccupationId).OnDelete(DeleteBehavior.Restrict);
    }
}
