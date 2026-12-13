using System.Text;
using Microsoft.Extensions.Configuration;

namespace eTeren.Model.Options;

public sealed class JwtOptions
{
    public const string KeyKey = "JWT_KEY";
    public const string IssuerKey = "JWT_ISSUER";
    public const string AudienceKey = "JWT_AUDIENCE";
    public const string AccessTokenMinutesKey = "JWT_ACCESS_TOKEN_MINUTES";
    public const string SessionDaysKey = "JWT_SESSION_DAYS";

    // HMAC-SHA256 needs a key of at least 256 bits.
    private const int MinKeyBytes = 32;

    public required string Key { get; init; }
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public required TimeSpan AccessTokenLifetime { get; init; }
    public required TimeSpan SessionLifetime { get; init; }

    public static JwtOptions FromConfiguration(IConfiguration configuration)
    {
        var key = configuration.GetRequiredValue(KeyKey);
        if (Encoding.UTF8.GetByteCount(key) < MinKeyBytes)
        {
            throw new InvalidOperationException($"Environment variable '{KeyKey}' must be at least {MinKeyBytes} characters long.");
        }

        return new JwtOptions
        {
            Key = key,
            Issuer = configuration.GetRequiredValue(IssuerKey),
            Audience = configuration.GetRequiredValue(AudienceKey),
            AccessTokenLifetime = TimeSpan.FromMinutes(configuration.GetRequiredInt(AccessTokenMinutesKey)),
            SessionLifetime = TimeSpan.FromDays(configuration.GetRequiredInt(SessionDaysKey)),
        };
    }
}
