using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GCTL.IntegrationTests;

public sealed class SharedComponentsTests : IClassFixture<AuthenticatedWebApplicationFactory>
{
    private readonly HttpClient client;

    public SharedComponentsTests(AuthenticatedWebApplicationFactory factory)
    {
        client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task ComponentsPage_RendersSharedControlsAndGrid()
    {
        var response = await client.GetAsync("/Components");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("GCTL ERP", content);
        Assert.Contains("id=\"appWrapper\"", content);
        Assert.Contains("class=\"app-topbar\"", content);
        Assert.Contains("Toggle navigation", content);
        Assert.Contains("select2Single", content);
        Assert.Contains("customMultiple", content);
        Assert.Contains("sharedComponentsGrid", content);
        Assert.Contains("/Components/GridData", content);
    }

    [Fact]
    public async Task SharedComponentsMenuItem_OpensItsControllerPage()
    {
        var response = await client.GetAsync("/Components");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("href=\"/Components\"", content);
        Assert.Contains("title=\"Shared components\"", content);
        Assert.Contains("Shared components", content);
    }

    [Fact]
    public async Task GridData_ReturnsGenericExampleRows()
    {
        var response = await client.GetAsync("/Components/GridData");
        var content = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();
        using var rows = JsonDocument.Parse(content);
        Assert.Equal(3, rows.RootElement.GetArrayLength());
        Assert.Equal("Example record one", rows.RootElement[0].GetProperty("name").GetString());
    }
}
