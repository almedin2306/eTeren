using eTeren.Model.Options;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace eTeren.API.Health;

public sealed class SqlServerHealthCheck(DatabaseOptions databaseOptions) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        // Checks that the server answers; the application database itself is created later by migrations.
        var serverOnly = new SqlConnectionStringBuilder(databaseOptions.ConnectionString) { InitialCatalog = string.Empty };
        await using var connection = new SqlConnection(serverOnly.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        return HealthCheckResult.Healthy("SQL Server is reachable.");
    }
}
