using System.ComponentModel.DataAnnotations;
using eTeren.Model.Constants;

namespace eTeren.Model.Requests;

public sealed class ForgotPasswordRequest
{
    [Required(ErrorMessage = ValidationRules.EmailMessage)]
    [RegularExpression(ValidationRules.EmailPattern, ErrorMessage = ValidationRules.EmailMessage)]
    public string Email { get; init; } = string.Empty;
}
