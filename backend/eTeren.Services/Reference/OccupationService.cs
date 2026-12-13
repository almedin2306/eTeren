using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Services.Crud;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

public sealed class OccupationService(ETerenDbContext db, ReferenceCache cache)
    : SimpleReferenceService<Occupation>(db, cache)
{
    protected override string EntityName => "occupation";

    protected override async Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken) =>
    [
        new(await Db.Users.CountAsync(e => e.OccupationId == id, cancellationToken), "user", "users"),
        new(await Db.VerificationRequests.CountAsync(e => e.OccupationId == id, cancellationToken), "verification request", "verification requests"),
    ];
}
