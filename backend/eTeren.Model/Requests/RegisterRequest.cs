using System.ComponentModel.DataAnnotations;
using eTeren.Model.Constants;
using eTeren.Model.Validation;

namespace eTeren.Model.Requests;

public sealed class RegisterRequest
{
    [Required(ErrorMessage = "Enter your first name.")]
    [MaxLength(ValidationRules.NameMaxLength, ErrorMessage = "Enter at most {1} characters.")]
    public string FirstName { get; init; } = string.Empty;

    [Required(ErrorMessage = "Enter your last name.")]
    [MaxLength(ValidationRules.NameMaxLength, ErrorMessage = "Enter at most {1} characters.")]
    public string LastName { get; init; } = string.Empty;

    [Required(ErrorMessage = ValidationRules.UsernameMessage)]
    [RegularExpression(ValidationRules.UsernamePattern, ErrorMessage = ValidationRules.UsernameMessage)]
    public string Username { get; init; } = string.Empty;

    [Required(ErrorMessage = ValidationRules.EmailMessage)]
    [RegularExpression(ValidationRules.EmailPattern, ErrorMessage = ValidationRules.EmailMessage)]
    [MaxLength(ValidationRules.EmailMaxLength, ErrorMessage = "Enter at most {1} characters.")]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = ValidationRules.PhoneMessage)]
    [RegularExpression(ValidationRules.PhonePattern, ErrorMessage = ValidationRules.PhoneMessage)]
    public string Phone { get; init; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Select a city from the list.")]
    public int CityId { get; init; }

    [Required(ErrorMessage = ValidationRules.PasswordMessage)]
    [RegularExpression(ValidationRules.PasswordPattern, ErrorMessage = ValidationRules.PasswordMessage)]
    [MaxUtf8Bytes(ValidationRules.PasswordMaxBytes, ErrorMessage = ValidationRules.PasswordMaxBytesMessage)]
    public string Password { get; init; } = string.Empty;

    [Required(ErrorMessage = "Enter the password again.")]
    [Compare(nameof(Password), ErrorMessage = ValidationRules.PasswordConfirmationMessage)]
    public string PasswordConfirmation { get; init; } = string.Empty;
}
