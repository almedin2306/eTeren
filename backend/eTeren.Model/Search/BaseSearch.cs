using System.ComponentModel.DataAnnotations;
using eTeren.Model.Constants;

namespace eTeren.Model.Search;

/// <summary>
/// Query parameters that every list endpoint has: search text and paging. Searches are records, so two with the same
/// values are equal and can be used as a cache key.
/// </summary>
public abstract record BaseSearch
{
    [MaxLength(ValidationRules.SearchMaxLength, ErrorMessage = "Enter at most {1} characters.")]
    public string? Search { get; init; }

    [Range(1, Paging.MaxPage, ErrorMessage = "Enter a page number from {1} to {2}.")]
    public int Page { get; init; } = 1;

    [Range(1, Paging.MaxPageSize, ErrorMessage = "Enter a page size from {1} to {2}.")]
    public int PageSize { get; init; } = Paging.DefaultPageSize;
}
