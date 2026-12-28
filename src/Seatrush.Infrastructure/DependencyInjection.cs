using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Seatrush.Application.Events;
using Seatrush.Infrastructure.Database;
using Seatrush.Infrastructure.Events;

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
        // EF Core borrows its connections from the same pool as everything else.
        services.AddDbContext<SeatrushDbContext>((provider, options) =>
            options.UseNpgsql(provider.GetRequiredService<NpgsqlDataSource>()));
        services.AddScoped<IEventStore, EventStore>();

        services.AddHealthChecks()
            .AddCheck<DatabaseHealthCheck>("database", timeout: TimeSpan.FromSeconds(2));

        return services;
    }

    /// <summary>Brings the database's tables up to date. Does nothing if they already are.</summary>
    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<SeatrushDbContext>().Database.MigrateAsync();
    }
}
