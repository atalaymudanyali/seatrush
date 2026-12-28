using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Seatrush.IntegrationTests;

/// <summary>The real API, started inside the test, with nobody at its database's address.</summary>
public sealed class ApiWithoutDatabase : WebApplicationFactory<Program>
{
    public const string Secret = "secret-from-the-exception";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Database", "Host=127.0.0.1;Port=1;Database=x;Username=x;Password=x");
        builder.ConfigureServices(services => services.AddTransient<IStartupFilter, BrokenAddresses>());
    }

    /// <summary>Adds two addresses that always fail, only for the tests.</summary>
    private sealed class BrokenAddresses : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            next(app);
            app.Map("/test/crash", broken => broken.Run(_ => throw new InvalidOperationException(Secret)));
            app.Map("/test/unreadable", broken => broken.Run(_ => throw new BadHttpRequestException(Secret)));
        };
    }
}
