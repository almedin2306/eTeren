using eTeren.Model.Enums;

namespace eTeren.Model.Search;

public record ReferenceSearch : BaseSearch
{
    public ReferenceSort SortBy { get; init; } = ReferenceSort.Newest;
}
