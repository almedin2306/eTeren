namespace eTeren.API.Auth;

public static class AuthSchemes
{
    /// <summary>
    /// Used only by the refresh endpoint: the signature, issuer, audience and session are checked, the expiry is not,
    /// because a client refreshes exactly when its access token has expired.
    /// </summary>
    public const string ExpiredAccessToken = "ExpiredAccessToken";
}
