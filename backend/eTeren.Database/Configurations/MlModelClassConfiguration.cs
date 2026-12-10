using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eTeren.Database.Configurations;

public class MlModelClassConfiguration : IEntityTypeConfiguration<MlModelClass>
{
    public void Configure(EntityTypeBuilder<MlModelClass> builder)
    {
        builder.HasIndex(e => new { e.MlModelId, e.SpeciesId }).IsUnique();
        builder.HasOne(e => e.MlModel).WithMany(m => m.Classes).HasForeignKey(e => e.MlModelId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Species).WithMany().HasForeignKey(e => e.SpeciesId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.MostConfusedWithSpecies).WithMany().HasForeignKey(e => e.MostConfusedWithSpeciesId).OnDelete(DeleteBehavior.Restrict);
    }
}
