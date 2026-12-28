using Microsoft.AspNetCore.Mvc;

namespace Seatrush.Api.Errors;

/// <summary>
/// Every error leaves the API in one shape: problem details (RFC 9457), plus a "code".
/// The sentence is for people and may be reworded. The code is for programs and stays.
/// </summary>
public static class ErrorFormat
{
    public static IServiceCollection AddErrorFormat(this IServiceCollection services) =>
        services.AddProblemDetails(options =>
            options.CustomizeProblemDetails = context => Describe(context.ProblemDetails));

    public static void UseErrorFormat(this WebApplication app)
    {
        // Something threw. It's logged in full, but the caller never sees the exception.
        app.UseExceptionHandler(new ExceptionHandlerOptions
        {
            // A request we can't read is the caller's mistake (4xx), not ours (500).
            StatusCodeSelector = exception => exception is BadHttpRequestException unreadable
                ? unreadable.StatusCode
                : StatusCodes.Status500InternalServerError,
        });

        // Nothing threw, but the answer is an error without a body, like an unknown address.
        app.UseStatusCodePages();
    }

    private static void Describe(ProblemDetails problem)
    {
        var (code, detail) = problem.Status switch
        {
            400 => ("bad_request", "The request couldn't be read. Check its format."),
            404 => ("not_found", "There is nothing at this address."),
            405 => ("method_not_allowed", "This address exists, but not for this HTTP method."),
            415 => ("unsupported_media_type", "Send the body as application/json."),
            >= 500 => ("internal_error", "Something went wrong on our side."),
            _ => ("request_failed", "The request failed."),
        };

        // Only fills gaps: an endpoint that knows better has already said so.
        problem.Detail ??= detail;
        problem.Extensions.TryAdd("code", code);
    }
}
