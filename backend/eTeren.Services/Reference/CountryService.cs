using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Services.Crud;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

public sealed class CountryService(ETerenDbContext db, ReferenceCache cache)
    : SimpleReferenceService<Country>(db, cache)
{
    protected override string EntityName => "country";

    protected override async Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken) =>
    [
        new(await Db.Cities.CountAsync(e => e.CountryId == id, cancellationToken), "city", "cities"),
    ];
}
