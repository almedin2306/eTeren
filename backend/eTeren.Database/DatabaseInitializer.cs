using eTeren.Database.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace eTeren.Database;

// Runs once when the API starts: creates or upgrades the database through migrations, then seeds it.
public class DatabaseInitializer(ETerenDbContext db, DataSeeder seeder, ILogger<DatabaseInitializer> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        var pending = (await db.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();
        await db.Database.MigrateAsync(cancellationToken);
        logger.LogInformation("Database is up to date; {Count} migration(s) applied.", pending.Count);

        await seeder.SeedAsync(cancellationToken);
    }
}
