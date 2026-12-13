namespace eTeren.Model.Responses;

public sealed record CityResponse(
    int Id,
    string Name,
    int CountryId,
    string CountryName,
    double Latitude,
    double Longitude);
