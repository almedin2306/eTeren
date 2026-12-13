using System.ComponentModel.DataAnnotations;

namespace eTeren.Model.Requests;

public sealed class RefreshRequest
{
    [Required(ErrorMessage = "The refresh token is required.")]
    public string RefreshToken { get; init; } = string.Empty;
}
