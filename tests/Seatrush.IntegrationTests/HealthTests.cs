using System.Net;

namespace Seatrush.IntegrationTests;

public class HealthTests(ApiWithoutDatabase api) : IClassFixture<ApiWithoutDatabase>
{
    [Fact]
    public async Task Without_a_database_the_API_is_alive_but_not_ready()
    {
        var client = api.CreateClient();

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/healthz")).StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.GetAsync("/readyz")).StatusCode);
    }
}
