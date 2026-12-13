using System.Security.Claims;

namespace eTeren.API.Auth;

public static class ClaimsPrincipalExtensions
{
    public static int? GetIntClaim(this ClaimsPrincipal? principal, string claimType) =>
        int.TryParse(principal?.FindFirstValue(claimType), out var value) ? value : null;
}
