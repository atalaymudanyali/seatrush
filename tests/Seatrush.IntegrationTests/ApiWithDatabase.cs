using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Seatrush.Infrastructure;
using Testcontainers.PostgreSql;

namespace Seatrush.IntegrationTests;

/// <summary>The real API with its own empty PostgreSQL, which is thrown away after the tests.</summary>
public sealed class ApiWithDatabase : WebApplicationFactory<Program>, IAsyncLifetime
{
    // The same version as in docker-compose.yml.
    private readonly PostgreSqlContainer postgres = new PostgreSqlBuilder("postgres:18-alpine").Build();

    public async Task InitializeAsync()
    {
        await postgres.StartAsync();
        await Services.MigrateDatabaseAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("ConnectionStrings:Database", postgres.GetConnectionString());

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await postgres.DisposeAsync();
    }
}
