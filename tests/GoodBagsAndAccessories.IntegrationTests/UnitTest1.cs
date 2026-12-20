using GoodBagsAndAccessories.Api;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GoodBagsAndAccessories.IntegrationTests;

public class ApiHealthTests : IClassFixture<WebApplicationFactory<ApiAssemblyMarker>>
{
    private readonly HttpClient client;

    public ApiHealthTests(WebApplicationFactory<ApiAssemblyMarker> factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task HealthEndpoint_ReturnsHealthyWithoutConnectingToDatabase()
    {
        var response = await client.GetAsync("/health");
        var content = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();
        Assert.Equal("Healthy", content);
    }
}
