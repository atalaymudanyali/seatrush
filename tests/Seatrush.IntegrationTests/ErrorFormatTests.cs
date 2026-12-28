using System.Net;
using System.Text.Json;

namespace Seatrush.IntegrationTests;

public class ErrorFormatTests(ApiWithoutDatabase api) : IClassFixture<ApiWithoutDatabase>
{
    [Theory]
    [InlineData("GET", "/no-such-address", HttpStatusCode.NotFound, "not_found")]
    [InlineData("POST", "/healthz", HttpStatusCode.MethodNotAllowed, "method_not_allowed")]
    [InlineData("GET", "/test/unreadable", HttpStatusCode.BadRequest, "bad_request")]
    [InlineData("GET", "/test/crash", HttpStatusCode.InternalServerError, "internal_error")]
    public async Task Every_error_has_the_same_shape(string method, string address, HttpStatusCode status, string code)
    {
        var response = await api.CreateClient().SendAsync(new HttpRequestMessage(new HttpMethod(method), address));
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = JsonDocument.Parse(body).RootElement;
        Assert.Equal((int)status, problem.GetProperty("status").GetInt32());
        Assert.Equal(code, problem.GetProperty("code").GetString());
        Assert.NotEmpty(problem.GetProperty("detail").GetString()!);

        // What went wrong inside stays inside.
        Assert.DoesNotContain(ApiWithoutDatabase.Secret, body);
    }
}
