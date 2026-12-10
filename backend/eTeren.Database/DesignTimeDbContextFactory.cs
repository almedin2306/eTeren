using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace eTeren.Database;

// Used only by the dotnet-ef tool on the developer machine. Adding a migration compares the model with the
// last snapshot and never connects, so no connection string is needed; the API applies migrations at startup.
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ETerenDbContext>
{
    public ETerenDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ETerenDbContext>().UseSqlServer().Options;
        return new ETerenDbContext(options);
    }
}
