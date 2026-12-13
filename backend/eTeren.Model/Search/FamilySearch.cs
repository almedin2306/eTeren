namespace eTeren.Model.Search;

public sealed record FamilySearch : ReferenceSearch
{
    public int? SubcategoryId { get; init; }
}
