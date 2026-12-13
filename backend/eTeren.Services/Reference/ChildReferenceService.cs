using System.Linq.Expressions;
using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Model.Exceptions;
using eTeren.Model.Requests;
using eTeren.Model.Search;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

/// <summary>
/// A reference table whose rows belong to a row of another one, for example a city to a country. Adds the filter by
/// parent, the check that the parent exists, and names that are unique only within one parent.
/// </summary>
public abstract class ChildReferenceService<TEntity, TParent, TResponse, TSearch, TRequest>(
    ETerenDbContext db, ReferenceCache cache)
    : ReferenceService<TEntity, TResponse, TSearch, TRequest>(db, cache)
    where TEntity : class, IReferenceEntity, new()
    where TParent : class, IReferenceEntity
    where TSearch : ReferenceSearch
    where TRequest : ReferenceRequest
{
    /// <summary>The name of the parent used in messages, for example "country".</summary>
    protected abstract string ParentName { get; }

    /// <summary>The request field that holds the parent id; the message about a wrong parent belongs to it.</summary>
    protected abstract string ParentField { get; }

    protected abstract int GetParentId(TRequest request);

    protected abstract int? GetParentId(TSearch search);

    protected abstract Expression<Func<TEntity, bool>> HasParent(int parentId);

    protected override IQueryable<TEntity> ApplyFilters(IQueryable<TEntity> query, TSearch search)
    {
        var filtered = base.ApplyFilters(query, search);
        return GetParentId(search) is { } parentId ? filtered.Where(HasParent(parentId)) : filtered;
    }

    protected override async Task ValidateAsync(TRequest request, int? id, CancellationToken cancellationToken)
    {
        var parentId = GetParentId(request);
        if (!await Db.Set<TParent>().AnyAsync(p => p.Id == parentId, cancellationToken))
        {
            throw new ValidationException(ParentField, $"Select a {ParentName} from the list.");
        }

        await base.ValidateAsync(request, id, cancellationToken);
    }

    protected override IQueryable<TEntity> RowsWithUniqueName(TRequest request) =>
        Db.Set<TEntity>().Where(HasParent(GetParentId(request)));

    protected override ValidationException DuplicateError() => new(nameof(ReferenceRequest.Name),
        $"Another {EntityName} in this {ParentName} already has this name. Enter a different one.");
}
