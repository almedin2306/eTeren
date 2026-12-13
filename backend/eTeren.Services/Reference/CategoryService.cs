using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Services.Crud;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

public sealed class CategoryService(ETerenDbContext db, ReferenceCache cache)
    : SimpleReferenceService<Category>(db, cache)
{
    protected override string EntityName => "category";

    protected override async Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken) =>
    [
        new(await Db.Subcategories.CountAsync(e => e.CategoryId == id, cancellationToken), "subcategory", "subcategories"),
    ];
}
