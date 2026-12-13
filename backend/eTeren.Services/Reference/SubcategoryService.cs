using System.Linq.Expressions;
using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Crud;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

public sealed class SubcategoryService(ETerenDbContext db, ReferenceCache cache)
    : ChildReferenceService<Subcategory, Category, SubcategoryResponse, SubcategorySearch, SubcategoryRequest>(db, cache)
{
    protected override string EntityName => "subcategory";

    protected override string ParentName => "category";

    protected override string ParentField => nameof(SubcategoryRequest.CategoryId);

    protected override Expression<Func<Subcategory, SubcategoryResponse>> ToResponse =>
        subcategory => new SubcategoryResponse(subcategory.Id, subcategory.Name, subcategory.CategoryId, subcategory.Category.Name);

    protected override int GetParentId(SubcategoryRequest request) => request.CategoryId;

    protected override int? GetParentId(SubcategorySearch search) => search.CategoryId;

    protected override Expression<Func<Subcategory, bool>> HasParent(int parentId) => subcategory => subcategory.CategoryId == parentId;

    protected override void Map(SubcategoryRequest request, Subcategory entity)
    {
        base.Map(request, entity);
        entity.CategoryId = request.CategoryId;
    }

    protected override async Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken) =>
    [
        new(await Db.Families.CountAsync(e => e.SubcategoryId == id, cancellationToken), "family", "families"),
        new(await Db.Observations.CountAsync(e => e.SubcategoryId == id, cancellationToken), "observation", "observations"),
        new(await Db.FieldTripSubcategories.CountAsync(e => e.SubcategoryId == id, cancellationToken), "field trip", "field trips"),
        new(await Db.Posts.CountAsync(e => e.SubcategoryId == id, cancellationToken), "post", "posts"),
    ];
}
