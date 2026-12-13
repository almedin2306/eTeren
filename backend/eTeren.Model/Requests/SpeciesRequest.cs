using System.ComponentModel.DataAnnotations;
using eTeren.Model.Constants;

namespace eTeren.Model.Requests;

// Category, subcategory and family are not sent: they follow from the genus.
public sealed class SpeciesRequest
{
    [Required(ErrorMessage = ValidationRules.ScientificNameMessage)]
    [MaxLength(ValidationRules.SpeciesNameMaxLength, ErrorMessage = ValidationRules.ScientificNameMessage)]
    public string ScientificName { get; init; } = string.Empty;

    [MaxLength(ValidationRules.SpeciesNameMaxLength, ErrorMessage = "Enter at most {1} characters.")]
    public string? CommonName { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a genus from the list.")]
    public int GenusId { get; init; }

    [MaxLength(ValidationRules.DescriptionMaxLength, ErrorMessage = "Enter at most {1} characters.")]
    public string? Description { get; init; }

    public bool IsSensitive { get; init; }
}
