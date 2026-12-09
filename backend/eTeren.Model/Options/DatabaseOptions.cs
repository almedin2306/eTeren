using Microsoft.Extensions.Configuration;

namespace eTeren.Model.Options;

public sealed class DatabaseOptions
{
    public const string ConnectionStringKey = "SQL_CONNECTION_STRING";

    public required string ConnectionString { get; init; }

    public static DatabaseOptions FromConfiguration(IConfiguration configuration) => new()
    {
        ConnectionString = configuration.GetRequiredValue(ConnectionStringKey),
    };
}
