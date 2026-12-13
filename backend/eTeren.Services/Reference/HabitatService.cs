using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Services.Crud;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

public sealed class HabitatService(ETerenDbContext db, ReferenceCache cache)
    : SimpleReferenceService<Habitat>(db, cache)
{
    protected override string EntityName => "habitat";

    protected override async Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken) =>
    [
        new(await Db.Observations.CountAsync(e => e.HabitatId == id, cancellationToken), "observation", "observations"),
    ];
}
