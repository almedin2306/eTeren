using eTeren.Model.Constants;
using eTeren.Model.Exceptions;
using eTeren.Services.Auth;

namespace eTeren.API.Auth;

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public int UserId => GetRequiredClaim(AppClaims.UserId);

    public int SessionId => GetRequiredClaim(AppClaims.SessionId);

    private int GetRequiredClaim(string claimType) =>
        httpContextAccessor.HttpContext?.User.GetIntClaim(claimType)
        ?? throw new UnauthorizedException("Log in to continue.");
}
