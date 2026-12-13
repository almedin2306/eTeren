using System.Linq.Expressions;
using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Model.Enums;
using eTeren.Model.Exceptions;
using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Crud;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

/// <summary>Search by name, sorting, the unique name rule and caching, shared by all reference tables.</summary>
public abstract class ReferenceService<TEntity, TResponse, TSearch, TRequest>(ETerenDbContext db, ReferenceCache cache)
    : CrudService<TEntity, TResponse, TResponse, TSearch, TRequest>(db)
    where TEntity : class, IReferenceEntity, new()
    where TSearch : ReferenceSearch
    where TRequest : ReferenceRequest
{
    protected override Expression<Func<TEntity, TResponse>> ToDetails => ToResponse;

    public override Task<PagedResponse<TResponse>> GetPageAsync(TSearch search, CancellationToken cancellationToken) =>
        cache.GetOrLoadAsync(typeof(TEntity), search, () => base.GetPageAsync(search, cancellationToken));

    protected override void OnSaved() => cache.Invalidate();

    protected override IQueryable<TEntity> ApplyFilters(IQueryable<TEntity> query, TSearch search)
    {
        if (string.IsNullOrWhiteSpace(search.Search))
        {
            return query;
        }

        var text = search.Search.Trim();
        return query.Where(e => e.Name.Contains(text));
    }

    // Ids grow with every insert, so the highest id is the newest row.
    protected override IQueryable<TEntity> ApplySort(IQueryable<TEntity> query, TSearch search) => search.SortBy switch
    {
        ReferenceSort.Name => query.OrderBy(e => e.Name).ThenBy(e => e.Id),
        _ => query.OrderByDescending(e => e.Id),
    };

    protected override async Task ValidateAsync(TRequest request, int? id, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        if (await RowsWithUniqueName(request).AnyAsync(e => e.Name == name && e.Id != id, cancellationToken))
        {
            throw DuplicateError();
        }
    }

    /// <summary>The rows among which the name must be unique: the whole table, or the rows with the same parent.</summary>
    protected virtual IQueryable<TEntity> RowsWithUniqueName(TRequest request) => Db.Set<TEntity>();

    protected override void Map(TRequest request, TEntity entity) => entity.Name = request.Name.Trim();

    protected override ValidationException DuplicateError() =>
        new(nameof(ReferenceRequest.Name), $"Another {EntityName} already has this name. Enter a different one.");
}
