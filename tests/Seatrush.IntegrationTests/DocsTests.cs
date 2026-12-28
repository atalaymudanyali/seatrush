namespace Seatrush.IntegrationTests;

public class DocsTests(ApiWithoutDatabase api) : IClassFixture<ApiWithoutDatabase>
{
    [Fact]
    public async Task The_docs_page_opens_and_the_description_lists_our_endpoints()
    {
        var client = api.CreateClient();

        Assert.Contains("Seatrush API", await client.GetStringAsync("/docs"));
        Assert.Contains("/healthz", await client.GetStringAsync("/openapi/v1.json"));
    }
}
