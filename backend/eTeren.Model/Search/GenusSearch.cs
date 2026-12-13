namespace eTeren.Model.Search;

public sealed record GenusSearch : ReferenceSearch
{
    public int? FamilyId { get; init; }
}
