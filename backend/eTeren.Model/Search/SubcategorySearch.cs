namespace eTeren.Model.Search;

public sealed record SubcategorySearch : ReferenceSearch
{
    public int? CategoryId { get; init; }
}
