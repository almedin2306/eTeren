namespace eTeren.Model.Responses;

public sealed record SpeciesResponse(
    int Id,
    string ScientificName,
    string? CommonName,
    string FamilyName,
    bool IsSensitive,
    int ObservationCount,
    int? MainImageId);
