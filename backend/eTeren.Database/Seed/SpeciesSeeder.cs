using eTeren.Database.Entities;
using eTeren.Model.Constants;
using eTeren.Model.Options;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Database.Seed;

/// <summary>
/// Fills the species catalogue while it is empty and copies the images of the species to the shared volume. Runs inside
/// the transaction of <see cref="DataSeeder"/>.
/// </summary>
public class SpeciesSeeder(ETerenDbContext db, FileStorageOptions storageOptions)
{
    // The images are copied next to the application when it is built (see eTeren.Database.csproj).
    private static readonly string ImageSourceFolder = Path.Combine(AppContext.BaseDirectory, "Seed", "Images");

    /// <summary>Returns the number of added species.</summary>
    public async Task<int> SeedAsync(CancellationToken cancellationToken)
    {
        if (await db.Species.AnyAsync(cancellationToken))
        {
            return 0;
        }

        // Genus names are unique only within a family, so a genus is matched by both names.
        var genusIds = await db.Genera
            .Select(g => new { Family = g.Family.Name, g.Name, g.Id })
            .ToDictionaryAsync(g => (g.Family, g.Name), g => g.Id, cancellationToken);

        Directory.CreateDirectory(Path.Combine(storageOptions.RootPath, StorageFolders.Species));
        foreach (var seed in SpeciesData.Species)
        {
            db.Species.Add(new Species
            {
                ScientificName = seed.ScientificName,
                CommonName = seed.CommonName,
                GenusId = genusIds.TryGetValue((seed.Family, seed.Genus), out var genusId)
                    ? genusId
                    : throw new InvalidOperationException(
                        $"Seeding needs the genus {seed.Genus} in the family {seed.Family}, which does not exist in the database."),
                Description = seed.Description,
                IsSensitive = seed.IsSensitive,
                CreatedAt = DateTime.UtcNow,
                Images = seed.ImageFiles.Select((file, index) => new SpeciesImage
                {
                    Path = CopyToStorage(file),
                    IsMain = index == 0,
                }).ToList(),
            });
        }

        return SpeciesData.Species.Count;
    }

    // Overwrites, because an earlier start may have stopped after copying the files and before saving the rows.
    private string CopyToStorage(string file)
    {
        var relativePath = $"{StorageFolders.Species}/{file}";
        File.Copy(Path.Combine(ImageSourceFolder, file), Path.Combine(storageOptions.RootPath, relativePath), overwrite: true);
        return relativePath;
    }
}
