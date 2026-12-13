using Microsoft.Extensions.Configuration;

namespace eTeren.Model.Options;

public sealed class SmtpOptions
{
    public const string HostKey = "SMTP_HOST";
    public const string PortKey = "SMTP_PORT";
    public const string UserKey = "SMTP_USER";
    public const string PasswordKey = "SMTP_PASSWORD";
    public const string UseSslKey = "SMTP_USE_SSL";
    public const string FromKey = "SMTP_FROM";

    public required string Host { get; init; }
    public required int Port { get; init; }
    public required string User { get; init; }
    public required string Password { get; init; }
    public required bool UseSsl { get; init; }
    public required string From { get; init; }

    public static SmtpOptions FromConfiguration(IConfiguration configuration) => new()
    {
        Host = configuration.GetRequiredValue(HostKey),
        Port = configuration.GetRequiredInt(PortKey),
        User = configuration.GetRequiredValue(UserKey),
        Password = configuration.GetRequiredValue(PasswordKey),
        UseSsl = configuration.GetRequiredBool(UseSslKey),
        From = configuration.GetRequiredValue(FromKey),
    };
}
