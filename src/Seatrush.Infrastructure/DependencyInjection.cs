using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Seatrush.Infrastructure.Database;

namespace Seatrush.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Plugs in everything that talks to the outside world.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");
        // Stopping here beats starting up and failing on the first request.
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:Database is not set.");

        services.AddNpgsqlDataSource(connectionString);
        services.AddHealthChecks()
            .AddCheck<DatabaseHealthCheck>("database", timeout: TimeSpan.FromSeconds(2));

        return services;
    }
}
