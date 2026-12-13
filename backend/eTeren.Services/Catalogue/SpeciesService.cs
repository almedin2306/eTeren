using System.Linq.Expressions;
using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Model.Enums;
using eTeren.Model.Exceptions;
using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Crud;
using eTeren.Services.Files;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Catalogue;

public sealed class SpeciesService(ETerenDbContext db, FileStorage storage)
    : CrudService<Species, SpeciesResponse, SpeciesDetailsResponse, SpeciesSearch, SpeciesRequest>(db)
{
    protected override string EntityName => "species";

    // Db.Observations.Count becomes a subquery, so a whole page with its counts is read by one SQL query.
    protected override Expression<Func<Species, SpeciesResponse>> ToResponse => species => new SpeciesResponse(
        species.Id,
        species.ScientificName,
        species.CommonName,
        species.Genus.Family.Name,
        species.IsSensitive,
        Db.Observations.Count(o => o.SpeciesId == species.Id),
        species.Images.Where(i => i.IsMain).Select(i => (int?)i.Id).FirstOrDefault());

    protected override Expression<Func<Species, SpeciesDetailsResponse>> ToDetails => species => new SpeciesDetailsResponse(
        species.Id,
        species.ScientificName,
        species.CommonName,
        species.Genus.Family.Subcategory.CategoryId,
        species.Genus.Family.Subcategory.Category.Name,
        species.Genus.Family.SubcategoryId,
        species.Genus.Family.Subcategory.Name,
        species.Genus.FamilyId,
        species.Genus.Family.Name,
        species.GenusId,
        species.Genus.Name,
        species.Description,
        species.IsSensitive,
        Db.Observations.Count(o => o.SpeciesId == species.Id),
        species.Images
            .OrderByDescending(i => i.IsMain).ThenBy(i => i.Id)
            .Select(i => new SpeciesImageResponse(i.Id, i.IsMain))
            .ToList());

    protected override IQueryable<Species> ApplyFilters(IQueryable<Species> query, SpeciesSearch search)
    {
        if (!string.IsNullOrWhiteSpace(search.Search))
        {
            var text = search.Search.Trim();
            query = query.Where(s => s.ScientificName.Contains(text) || s.CommonName!.Contains(text));
        }

        if (search.CategoryId is { } categoryId)
        {
            query = query.Where(s => s.Genus.Family.Subcategory.CategoryId == categoryId);
        }

        if (search.SubcategoryId is { } subcategoryId)
        {
            query = query.Where(s => s.Genus.Family.SubcategoryId == subcategoryId);
        }

        if (search.FamilyId is { } familyId)
        {
            query = query.Where(s => s.Genus.FamilyId == familyId);
        }

        return query;
    }

    // Scientific names are unique and ids grow with every insert, so every order is the same on each page.
    protected override IQueryable<Species> ApplySort(IQueryable<Species> query, SpeciesSearch search) => search.SortBy switch
    {
        SpeciesSort.ScientificName => query.OrderBy(s => s.ScientificName),
        SpeciesSort.MostObserved => query
            .OrderByDescending(s => Db.Observations.Count(o => o.SpeciesId == s.Id))
            .ThenBy(s => s.ScientificName),
        _ => query.OrderByDescending(s => s.Id),
    };

    protected override async Task ValidateAsync(SpeciesRequest request, int? id, CancellationToken cancellationToken)
    {
        if (!await Db.Genera.AnyAsync(g => g.Id == request.GenusId, cancellationToken))
        {
            throw new ValidationException(nameof(request.GenusId), "Select a genus from the list.");
        }

        var name = request.ScientificName.Trim();
        if (await Db.Species.AnyAsync(s => s.ScientificName == name && s.Id != id, cancellationToken))
        {
            throw DuplicateError();
        }
    }

    protected override Species CreateEntity() => new() { CreatedAt = DateTime.UtcNow };

    protected override void Map(SpeciesRequest request, Species entity)
    {
        entity.ScientificName = request.ScientificName.Trim();
        entity.CommonName = TrimToNull(request.CommonName);
        entity.GenusId = request.GenusId;
        entity.Description = TrimToNull(request.Description);
        entity.IsSensitive = request.IsSensitive;
    }

    protected override async Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken) =>
    [
        new(await Db.Observations.CountAsync(o => o.SpeciesId == id, cancellationToken), "observation", "observations"),
        new(await Db.Identifications.CountAsync(i => i.SpeciesId == id, cancellationToken), "identification", "identifications"),
        new(await Db.SpeciesPredictions.CountAsync(
            p => p.AcceptedSpeciesId == id || p.Candidates.Any(c => c.SpeciesId == id), cancellationToken),
            "AI suggestion", "AI suggestions"),
        new(await Db.MlModels.CountAsync(
            m => m.Classes.Any(c => c.SpeciesId == id || c.MostConfusedWithSpeciesId == id), cancellationToken),
            "AI model", "AI models"),
    ];

    protected override ValidationException DuplicateError() => new(nameof(SpeciesRequest.ScientificName),
        "Another species already has this scientific name. Enter a different one.");

    // The database deletes the image rows together with the species; their files are deleted here.
    public override async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var paths = await Db.SpeciesImages.Where(i => i.SpeciesId == id).Select(i => i.Path).ToListAsync(cancellationToken);
        await base.DeleteAsync(id, cancellationToken);
        paths.ForEach(storage.Delete);
    }

    private static string? TrimToNull(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
