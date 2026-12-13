using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Services.Crud;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

public sealed class SexService(ETerenDbContext db, ReferenceCache cache)
    : SimpleReferenceService<Sex>(db, cache)
{
    protected override string EntityName => "sex";

    protected override async Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken) =>
    [
        new(await Db.Observations.CountAsync(e => e.SexId == id, cancellationToken), "observation", "observations"),
    ];
}
