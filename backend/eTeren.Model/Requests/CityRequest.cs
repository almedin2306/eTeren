using System.ComponentModel.DataAnnotations;
using eTeren.Model.Constants;

namespace eTeren.Model.Requests;

public sealed class CityRequest : ReferenceRequest
{
    private const string LocationMessage = "Pick the location of the city on the map.";

    [Range(1, int.MaxValue, ErrorMessage = "Select a country from the list.")]
    public int CountryId { get; init; }

    // Nullable, so a missing coordinate is an error and not the point 0, 0.
    [Required(ErrorMessage = LocationMessage)]
    [Range(ValidationRules.LatitudeMin, ValidationRules.LatitudeMax, ErrorMessage = LocationMessage)]
    public double? Latitude { get; init; }

    [Required(ErrorMessage = LocationMessage)]
    [Range(ValidationRules.LongitudeMin, ValidationRules.LongitudeMax, ErrorMessage = LocationMessage)]
    public double? Longitude { get; init; }
}
