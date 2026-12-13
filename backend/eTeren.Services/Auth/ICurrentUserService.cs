namespace eTeren.Services.Auth;

/// <summary>The signed-in user, read only from the validated access token.</summary>
public interface ICurrentUserService
{
    int UserId { get; }

    int SessionId { get; }
}
