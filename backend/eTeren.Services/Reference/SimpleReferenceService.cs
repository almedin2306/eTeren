using System.Linq.Expressions;
using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;

namespace eTeren.Services.Reference;

/// <summary>A reference table that has only a name.</summary>
public abstract class SimpleReferenceService<TEntity>(ETerenDbContext db, ReferenceCache cache)
    : ReferenceService<TEntity, ReferenceResponse, ReferenceSearch, ReferenceRequest>(db, cache)
    where TEntity : class, IReferenceEntity, new()
{
    protected override Expression<Func<TEntity, ReferenceResponse>> ToResponse =>
        entity => new ReferenceResponse(entity.Id, entity.Name);
}
