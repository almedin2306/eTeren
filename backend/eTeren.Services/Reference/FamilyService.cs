using System.Linq.Expressions;
using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Crud;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

public sealed class FamilyService(ETerenDbContext db, ReferenceCache cache)
    : ChildReferenceService<Family, Subcategory, FamilyResponse, FamilySearch, FamilyRequest>(db, cache)
{
    protected override string EntityName => "family";

    protected override string ParentName => "subcategory";

    protected override string ParentField => nameof(FamilyRequest.SubcategoryId);

    protected override Expression<Func<Family, FamilyResponse>> ToResponse =>
        family => new FamilyResponse(family.Id, family.Name, family.SubcategoryId, family.Subcategory.Name);

    protected override int GetParentId(FamilyRequest request) => request.SubcategoryId;

    protected override int? GetParentId(FamilySearch search) => search.SubcategoryId;

    protected override Expression<Func<Family, bool>> HasParent(int parentId) => family => family.SubcategoryId == parentId;

    protected override void Map(FamilyRequest request, Family entity)
    {
        base.Map(request, entity);
        entity.SubcategoryId = request.SubcategoryId;
    }

    protected override async Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken) =>
    [
        new(await Db.Genera.CountAsync(e => e.FamilyId == id, cancellationToken), "genus", "genera"),
    ];
}
