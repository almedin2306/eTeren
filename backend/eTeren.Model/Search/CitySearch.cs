namespace eTeren.Model.Search;

public sealed record CitySearch : ReferenceSearch
{
    public int? CountryId { get; init; }
}
