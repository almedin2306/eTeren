using System.Linq.Expressions;
using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Crud;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

public sealed class GenusService(ETerenDbContext db, ReferenceCache cache)
    : ChildReferenceService<Genus, Family, GenusResponse, GenusSearch, GenusRequest>(db, cache)
{
    protected override string EntityName => "genus";

    protected override string ParentName => "family";

    protected override string ParentField => nameof(GenusRequest.FamilyId);

    protected override Expression<Func<Genus, GenusResponse>> ToResponse =>
        genus => new GenusResponse(genus.Id, genus.Name, genus.FamilyId, genus.Family.Name);

    protected override int GetParentId(GenusRequest request) => request.FamilyId;

    protected override int? GetParentId(GenusSearch search) => search.FamilyId;

    protected override Expression<Func<Genus, bool>> HasParent(int parentId) => genus => genus.FamilyId == parentId;

    protected override void Map(GenusRequest request, Genus entity)
    {
        base.Map(request, entity);
        entity.FamilyId = request.FamilyId;
    }

    protected override async Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken) =>
    [
        new(await Db.Species.CountAsync(e => e.GenusId == id, cancellationToken), "species", "species"),
    ];
}
