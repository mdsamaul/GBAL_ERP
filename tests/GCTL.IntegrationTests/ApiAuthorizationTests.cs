using System.Net;
using GCTL.Api;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GCTL.IntegrationTests;

public sealed class ApiAuthorizationTests
{
    [Fact]
    public async Task ProtectedUserEndpoint_ReturnsUnauthorizedWithoutAuthentication()
    {
        using var factory = new WebApplicationFactory<ApiAssemblyMarker>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedUserEndpoint_ReturnsForbiddenWithoutRequiredPermission()
    {
        using var factory = new AuthenticatedApiApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedAuditEventEndpoint_ReturnsUnauthorizedWithoutAuthentication()
    {
        using var factory = new WebApplicationFactory<ApiAssemblyMarker>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/audit/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
