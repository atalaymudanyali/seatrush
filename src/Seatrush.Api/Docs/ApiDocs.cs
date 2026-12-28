using Scalar.AspNetCore;

namespace Seatrush.Api.Docs;

/// <summary>/openapi/v1.json describes the API for programs, and /docs shows that to people.</summary>
public static class ApiDocs
{
    public static IServiceCollection AddApiDocs(this IServiceCollection services) =>
        services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
        {
            document.Info.Title = "Seatrush API";
            document.Info.Description =
                "Event tickets, built for the minute they go on sale. "
                + "Every error is problem details (RFC 9457) with a stable `code`.";
            return Task.CompletedTask;
        }));

    public static void MapApiDocs(this WebApplication app)
    {
        app.MapOpenApi();
        // Only our API: no buttons for Scalar's own services, and nothing sent to them.
        app.MapScalarApiReference("/docs", options => options
            .WithTitle("Seatrush API")
            .HideDeveloperTools()
            .DisableAgent()
            .DisableMcp()
            .DisableTelemetry()
            .DisableDefaultFonts());
    }
}
