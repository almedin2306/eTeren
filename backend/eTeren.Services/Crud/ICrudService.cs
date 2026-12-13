using eTeren.Model.Responses;
using eTeren.Model.Search;

namespace eTeren.Services.Crud;

/// <summary>
/// TResponse is one row of a list; TDetails is the full record, for tables whose lists leave something out.
/// </summary>
public interface ICrudService<TResponse, TDetails, TSearch, TRequest>
    where TSearch : BaseSearch
{
    Task<PagedResponse<TResponse>> GetPageAsync(TSearch search, CancellationToken cancellationToken);

    Task<DetailsResponse<TDetails>> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<TDetails> CreateAsync(TRequest request, CancellationToken cancellationToken);

    Task<TDetails> UpdateAsync(int id, TRequest request, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
