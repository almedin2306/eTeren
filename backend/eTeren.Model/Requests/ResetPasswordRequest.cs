using System.ComponentModel.DataAnnotations;
using eTeren.Model.Constants;
using eTeren.Model.Validation;

namespace eTeren.Model.Requests;

public sealed class ResetPasswordRequest
{
    private const string CodeMessage = "Enter the 8-character code from the e-mail.";

    [Required(ErrorMessage = ValidationRules.EmailMessage)]
    [RegularExpression(ValidationRules.EmailPattern, ErrorMessage = ValidationRules.EmailMessage)]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = CodeMessage)]
    [RegularExpression("^[A-Za-z0-9]{8}$", ErrorMessage = CodeMessage)]
    public string Code { get; init; } = string.Empty;

    [Required(ErrorMessage = ValidationRules.PasswordMessage)]
    [RegularExpression(ValidationRules.PasswordPattern, ErrorMessage = ValidationRules.PasswordMessage)]
    [MaxUtf8Bytes(ValidationRules.PasswordMaxBytes, ErrorMessage = ValidationRules.PasswordMaxBytesMessage)]
    public string NewPassword { get; init; } = string.Empty;

    [Required(ErrorMessage = "Enter the new password again.")]
    [Compare(nameof(NewPassword), ErrorMessage = ValidationRules.PasswordConfirmationMessage)]
    public string NewPasswordConfirmation { get; init; } = string.Empty;
}
