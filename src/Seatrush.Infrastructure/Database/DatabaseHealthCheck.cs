using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace Seatrush.Infrastructure.Database;

/// <summary>Asks PostgreSQL the smallest possible question, to see if it answers.</summary>
internal sealed class DatabaseHealthCheck(NpgsqlDataSource database) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        // WaitAsync gives up when the time is over, even if the driver doesn't. Without it,
        // a database that freezes (instead of stopping) kept this waiting for over 20 seconds.
        await AskAsync(cancellationToken).WaitAsync(cancellationToken);

        // No catch: an error or a timeout already counts as unhealthy.
        return HealthCheckResult.Healthy();
    }

    private async Task AskAsync(CancellationToken cancellationToken)
    {
        await using var command = database.CreateCommand("SELECT 1");
        await command.ExecuteScalarAsync(cancellationToken);
    }
}
