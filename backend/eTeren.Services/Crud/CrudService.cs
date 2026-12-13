using System.Linq.Expressions;
using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Model.Exceptions;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Crud;

/// <summary>
/// The steps that list, read, create, update and delete have in common for every table. A derived service supplies
/// only what differs: filters, sorting, mapping, validation and which tables use the record.
/// </summary>
public abstract class CrudService<TEntity, TResponse, TDetails, TSearch, TRequest>(ETerenDbContext db)
    : ICrudService<TResponse, TDetails, TSearch, TRequest>
    where TEntity : class, IEntity, new()
    where TSearch : BaseSearch
{
    protected ETerenDbContext Db { get; } = db;

    /// <summary>The name used in messages, for example "habitat".</summary>
    protected abstract string EntityName { get; }

    /// <summary>An expression, so EF Core turns it into SQL and reads only the columns of the response.</summary>
    protected abstract Expression<Func<TEntity, TResponse>> ToResponse { get; }

    protected abstract Expression<Func<TEntity, TDetails>> ToDetails { get; }

    protected abstract IQueryable<TEntity> ApplyFilters(IQueryable<TEntity> query, TSearch search);

    protected abstract IQueryable<TEntity> ApplySort(IQueryable<TEntity> query, TSearch search);

    /// <summary>Checks the rules that need the database. The id is null for a new record.</summary>
    protected abstract Task ValidateAsync(TRequest request, int? id, CancellationToken cancellationToken);

    /// <summary>A new row with the values that do not come from the request.</summary>
    protected virtual TEntity CreateEntity() => new();

    protected abstract void Map(TRequest request, TEntity entity);

    protected abstract Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken);

    /// <summary>The error for a duplicate that passed validation because another request saved it first.</summary>
    protected abstract ValidationException DuplicateError();

    /// <summary>Runs after every successful create, update and delete.</summary>
    protected virtual void OnSaved()
    {
    }

    public virtual async Task<PagedResponse<TResponse>> GetPageAsync(TSearch search, CancellationToken cancellationToken)
    {
        var query = ApplyFilters(Db.Set<TEntity>().AsNoTracking(), search);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await ApplySort(query, search)
            .Skip((search.Page - 1) * search.PageSize)
            .Take(search.PageSize)
            .Select(ToResponse)
            .ToListAsync(cancellationToken);

        return new PagedResponse<TResponse>(items, totalCount, search.Page, search.PageSize);
    }

    public async Task<DetailsResponse<TDetails>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var item = await GetDetailsAsync(id, cancellationToken);
        return new DetailsResponse<TDetails>(item, await GetDeleteBlockedReasonAsync(id, cancellationToken));
    }

    public async Task<TDetails> CreateAsync(TRequest request, CancellationToken cancellationToken)
    {
        await ValidateAsync(request, null, cancellationToken);

        var entity = CreateEntity();
        Map(request, entity);
        Db.Set<TEntity>().Add(entity);
        await SaveAsync(cancellationToken);

        return await GetDetailsAsync(entity.Id, cancellationToken);
    }

    public async Task<TDetails> UpdateAsync(int id, TRequest request, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        await ValidateAsync(request, id, cancellationToken);

        Map(request, entity);
        await SaveAsync(cancellationToken);

        return await GetDetailsAsync(id, cancellationToken);
    }

    public virtual async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        var blockedReason = await GetDeleteBlockedReasonAsync(id, cancellationToken);
        if (blockedReason is not null)
        {
            throw new BusinessException(blockedReason);
        }

        Db.Set<TEntity>().Remove(entity);
        await SaveAsync(cancellationToken);
    }

    private async Task<TEntity> FindAsync(int id, CancellationToken cancellationToken) =>
        await Db.Set<TEntity>().SingleOrDefaultAsync(e => e.Id == id, cancellationToken) ?? throw NotFound();

    private async Task<TDetails> GetDetailsAsync(int id, CancellationToken cancellationToken) =>
        await Db.Set<TEntity>().AsNoTracking().Where(e => e.Id == id).Select(ToDetails)
            .SingleOrDefaultAsync(cancellationToken) ?? throw NotFound();

    private async Task<string?> GetDeleteBlockedReasonAsync(int id, CancellationToken cancellationToken)
    {
        var usages = (await GetUsagesAsync(id, cancellationToken)).Where(usage => usage.Count > 0).ToList();
        return usages.Count == 0 ? null : $"Used by {string.Join(", ", usages)}, so it can't be deleted.";
    }

    // The checks before saving give the usual messages. The database has the last word when two requests run at the
    // same moment, and its errors become messages here.
    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Db.SaveChangesAsync(cancellationToken);
            OnSaved();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw NotFound();
        }
        catch (DbUpdateException exception) when (exception.IsUniqueIndexViolation())
        {
            throw DuplicateError();
        }
        catch (DbUpdateException exception) when (exception.IsForeignKeyViolation())
        {
            throw new BusinessException(
                $"The {EntityName} could not be saved or deleted because a related record has just changed. Try again.");
        }
    }

    private NotFoundException NotFound() => new($"This {EntityName} does not exist. It may have been deleted.");
}
