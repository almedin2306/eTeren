using eTeren.Model.Enums;

namespace eTeren.Model.Search;

public sealed record SpeciesSearch : BaseSearch
{
    public int? CategoryId { get; init; }

    public int? SubcategoryId { get; init; }

    public int? FamilyId { get; init; }

    public SpeciesSort SortBy { get; init; } = SpeciesSort.Newest;
}
