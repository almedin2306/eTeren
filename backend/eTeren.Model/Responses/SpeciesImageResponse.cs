namespace eTeren.Model.Responses;

// The image itself is read from /api/species/{speciesId}/images/{id}.
public sealed record SpeciesImageResponse(int Id, bool IsMain);
