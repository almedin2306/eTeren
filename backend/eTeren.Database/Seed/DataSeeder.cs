using eTeren.Database.Entities;
using eTeren.Database.Security;
using eTeren.Model.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace eTeren.Database.Seed;

// Runtime seeder. Idempotent: a reference table and the species catalogue are filled only while they are empty and a test
// account only while its username does not exist, so restarting the API never duplicates rows.
public class DataSeeder(ETerenDbContext db, SpeciesSeeder speciesSeeder, ILogger<DataSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        await AddIfEmptyAsync(db.Countries, ReferenceData.Countries.Select(name => new Country { Name = name }), cancellationToken);
        await AddIfEmptyAsync(db.Habitats, ReferenceData.Habitats.Select(name => new Habitat { Name = name }), cancellationToken);
        await AddIfEmptyAsync(db.Sexes, ReferenceData.Sexes.Select(name => new Sex { Name = name }), cancellationToken);
        await AddIfEmptyAsync(db.LifeStages, ReferenceData.LifeStages.Select(name => new LifeStage { Name = name }), cancellationToken);
        await AddIfEmptyAsync(db.ObservationMethods, ReferenceData.ObservationMethods.Select(name => new ObservationMethod { Name = name }), cancellationToken);
        await AddIfEmptyAsync(db.Occupations, ReferenceData.Occupations.Select(name => new Occupation { Name = name }), cancellationToken);
        await AddIfEmptyAsync(db.TripDifficulties, ReferenceData.TripDifficulties.Select(name => new TripDifficulty { Name = name }), cancellationToken);
        await AddMissingRolesAsync(cancellationToken);
        await SeedTaxonomyAsync(cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        await SeedCitiesAsync(cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        var addedUsers = await SeedTestUsersAsync(cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        var addedSpecies = await speciesSeeder.SeedAsync(cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        logger.LogInformation("Seeding finished; {UserCount} test account(s) and {SpeciesCount} species added.",
            addedUsers, addedSpecies);
    }

    private static async Task AddIfEmptyAsync<T>(DbSet<T> set, IEnumerable<T> rows, CancellationToken cancellationToken)
        where T : class
    {
        if (!await set.AnyAsync(cancellationToken))
        {
            set.AddRange(rows);
        }
    }

    // Role names come from code (Roles), so every missing one is added, also after the first start.
    private async Task AddMissingRolesAsync(CancellationToken cancellationToken)
    {
        var existing = await db.Roles.Select(r => r.Name).ToListAsync(cancellationToken);
        db.Roles.AddRange(Roles.All.Except(existing).Select(name => new Role { Name = name }));
    }

    private async Task SeedTaxonomyAsync(CancellationToken cancellationToken)
    {
        if (await db.Categories.AnyAsync(cancellationToken))
        {
            return;
        }

        foreach (var categorySeed in ReferenceData.Taxonomy)
        {
            var category = new Category { Name = categorySeed.Name };
            db.Categories.Add(category);

            foreach (var subcategorySeed in categorySeed.Subcategories)
            {
                var subcategory = new Subcategory { Name = subcategorySeed.Name, Category = category };
                db.Subcategories.Add(subcategory);

                foreach (var familySeed in subcategorySeed.Families)
                {
                    var family = new Family { Name = familySeed.Name, Subcategory = subcategory };
                    db.Families.Add(family);
                    db.Genera.AddRange(familySeed.Genera.Select(name => new Genus { Name = name, Family = family }));
                }
            }
        }
    }

    private async Task SeedCitiesAsync(CancellationToken cancellationToken)
    {
        if (await db.Cities.AnyAsync(cancellationToken))
        {
            return;
        }

        var countryIds = await db.Countries.ToDictionaryAsync(c => c.Name, c => c.Id, cancellationToken);
        db.Cities.AddRange(ReferenceData.Cities.Select(seed => new City
        {
            Name = seed.Name,
            CountryId = RequireId(countryIds, seed.Country, "country"),
            Latitude = seed.Latitude,
            Longitude = seed.Longitude,
        }));
    }

    private async Task<int> SeedTestUsersAsync(CancellationToken cancellationToken)
    {
        var existingUsernames = await db.Users.Select(u => u.Username).ToListAsync(cancellationToken);
        var missing = ReferenceData.TestUsers.Where(seed => !existingUsernames.Contains(seed.Username)).ToList();
        if (missing.Count == 0)
        {
            return 0;
        }

        // City names are unique only within a country, so cities are matched by country and name.
        var cityIds = await db.Cities
            .Select(c => new { Country = c.Country.Name, c.Name, c.Id })
            .ToDictionaryAsync(c => (c.Country, c.Name), c => c.Id, cancellationToken);
        var occupationIds = await db.Occupations.ToDictionaryAsync(o => o.Name, o => o.Id, cancellationToken);
        var roleIds = await db.Roles.ToDictionaryAsync(r => r.Name, r => r.Id, cancellationToken);

        foreach (var seed in missing)
        {
            db.Users.Add(new User
            {
                Username = seed.Username,
                FirstName = seed.FirstName,
                LastName = seed.LastName,
                Email = seed.Email,
                Phone = seed.Phone,
                PasswordHash = PasswordHasher.Hash(ReferenceData.TestPassword),
                CityId = RequireId(cityIds, (seed.Country, seed.City), "city"),
                OccupationId = seed.Occupation is null ? null : RequireId(occupationIds, seed.Occupation, "occupation"),
                Title = seed.Title,
                IsVerifiedResearcher = seed.IsVerifiedResearcher,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UserRoles = seed.Roles.Select(role => new UserRole { RoleId = RequireId(roleIds, role, "role") }).ToList(),
            });
        }

        return missing.Count;
    }

    // A reference row the seed needs may have been renamed by an admin; stop startup with a message that names it.
    private static int RequireId<TKey>(Dictionary<TKey, int> ids, TKey key, string kind)
        where TKey : notnull
    {
        return ids.TryGetValue(key, out var id)
            ? id
            : throw new InvalidOperationException($"Seeding needs the {kind} {key}, which does not exist in the database.");
    }
}
