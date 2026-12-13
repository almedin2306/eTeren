using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Services.Crud;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

public sealed class TripDifficultyService(ETerenDbContext db, ReferenceCache cache)
    : SimpleReferenceService<TripDifficulty>(db, cache)
{
    protected override string EntityName => "trip difficulty";

    protected override async Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken) =>
    [
        new(await Db.FieldTrips.CountAsync(e => e.TripDifficultyId == id, cancellationToken), "field trip", "field trips"),
    ];
}
