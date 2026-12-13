using System.ComponentModel.DataAnnotations;
using eTeren.Model.Constants;

namespace eTeren.Model.Requests;

public class ReferenceRequest
{
    [Required(ErrorMessage = ValidationRules.ReferenceNameMessage)]
    [MaxLength(ValidationRules.ReferenceNameMaxLength, ErrorMessage = ValidationRules.ReferenceNameMessage)]
    public string Name { get; init; } = string.Empty;
}
