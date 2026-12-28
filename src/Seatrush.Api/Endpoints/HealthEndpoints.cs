using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Seatrush.Api.Endpoints;

public static class HealthEndpoints
{
    public static void MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        // "Is the process alive?" It doesn't look at the database: restarting the API
        // wouldn't fix a database that's down.
        app.MapGet("/healthz", () => Results.Ok(new { status = "alive" }))
            .WithTags("Health")
            .WithSummary("Is the API running?");

        // "Can it do its work?" Runs every registered check, and answers 503 if one fails.
        app.MapHealthChecks("/readyz", new HealthCheckOptions
        {
            // Says yes or no, but not why: the reason goes to the log, not to strangers.
            ResponseWriter = (context, report) => context.Response.WriteAsJsonAsync(new
            {
                status = report.Status == HealthStatus.Healthy ? "ready" : "not ready",
            }),
        });
    }
}
