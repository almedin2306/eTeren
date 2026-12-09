using Microsoft.Extensions.Configuration;

namespace eTeren.Model.Options;

public sealed class RabbitMqOptions
{
    public const string HostKey = "RABBITMQ_HOST";
    public const string PortKey = "RABBITMQ_PORT";
    public const string UserKey = "RABBITMQ_USER";
    public const string PasswordKey = "RABBITMQ_PASSWORD";

    public required string Host { get; init; }
    public required int Port { get; init; }
    public required string User { get; init; }
    public required string Password { get; init; }

    public static RabbitMqOptions FromConfiguration(IConfiguration configuration) => new()
    {
        Host = configuration.GetRequiredValue(HostKey),
        Port = configuration.GetRequiredInt(PortKey),
        User = configuration.GetRequiredValue(UserKey),
        Password = configuration.GetRequiredValue(PasswordKey),
    };
}
