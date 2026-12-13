using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using eTeren.Model.Constants;
using eTeren.Model.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace eTeren.Services.Auth;

/// <summary>Creates access and refresh tokens and defines the rules by which an access token is validated.</summary>
public sealed class TokenService(JwtOptions options)
{
    private const int RefreshTokenBytes = 32;

    private static readonly JsonWebTokenHandler TokenHandler = new();

    public static TokenValidationParameters CreateValidationParameters(JwtOptions options, bool validateLifetime) => new()
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = CreateSigningKey(options),
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        ValidateIssuer = true,
        ValidIssuer = options.Issuer,
        ValidateAudience = true,
        ValidAudience = options.Audience,
        ValidateLifetime = validateLifetime,
        ClockSkew = TimeSpan.Zero,
        NameClaimType = AppClaims.UserId,
        RoleClaimType = AppClaims.Role,
    };

    public string CreateAccessToken(int userId, int sessionId, IEnumerable<string> roles)
    {
        var now = DateTime.UtcNow;
        var claims = new List<Claim>
        {
            new(AppClaims.UserId, userId.ToString()),
            new(AppClaims.SessionId, sessionId.ToString()),
        };
        claims.AddRange(roles.Select(role => new Claim(AppClaims.Role, role)));

        return TokenHandler.CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = options.Issuer,
            Audience = options.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = now.Add(options.AccessTokenLifetime),
            SigningCredentials = new SigningCredentials(CreateSigningKey(options), SecurityAlgorithms.HmacSha256),
        });
    }

    public string CreateRefreshToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(RefreshTokenBytes));

    // A refresh token is 256 random bits, so a fast hash without salt is safe here and the row can be found by it.
    // Passwords and reset codes are guessable and use BCrypt instead.
    public string HashRefreshToken(string refreshToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));

    private static SymmetricSecurityKey CreateSigningKey(JwtOptions options) => new(Encoding.UTF8.GetBytes(options.Key));
}
