using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Services.Crud;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

public sealed class ObservationMethodService(ETerenDbContext db, ReferenceCache cache)
    : SimpleReferenceService<ObservationMethod>(db, cache)
{
    protected override string EntityName => "observation method";

    protected override async Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken) =>
    [
        new(await Db.Observations.CountAsync(e => e.ObservationMethodId == id, cancellationToken), "observation", "observations"),
    ];
}
