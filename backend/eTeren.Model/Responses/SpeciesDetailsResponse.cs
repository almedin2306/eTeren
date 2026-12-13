namespace eTeren.Model.Responses;

public sealed record SpeciesDetailsResponse(
    int Id,
    string ScientificName,
    string? CommonName,
    int CategoryId,
    string CategoryName,
    int SubcategoryId,
    string SubcategoryName,
    int FamilyId,
    string FamilyName,
    int GenusId,
    string GenusName,
    string? Description,
    bool IsSensitive,
    int ObservationCount,
    IReadOnlyList<SpeciesImageResponse> Images);
