using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Services.Crud;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

public sealed class LifeStageService(ETerenDbContext db, ReferenceCache cache)
    : SimpleReferenceService<LifeStage>(db, cache)
{
    protected override string EntityName => "life stage";

    protected override async Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken) =>
    [
        new(await Db.Observations.CountAsync(e => e.LifeStageId == id, cancellationToken), "observation", "observations"),
    ];
}
