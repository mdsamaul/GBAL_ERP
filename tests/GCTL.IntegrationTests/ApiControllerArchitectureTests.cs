using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using GCTL.Api;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GCTL.IntegrationTests;

public sealed class ApiControllerArchitectureTests
{
    [Fact]
    public async Task OpenApiDocument_ContainsEveryExistingApiRouteAndOperation()
    {
        using var factory = new WebApplicationFactory<ApiAssemblyMarker>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var paths = document.RootElement.GetProperty("paths");
        var expectedOperations = new (string Path, string Method, string OperationId)[]
        {
            ("/api/auth/csrf", "get", "GetGctlAntiforgeryToken"),
            ("/api/auth/login", "post", "GctlApiLogin"),
            ("/api/auth/confirm-email", "post", "ConfirmGctlEmail"),
            ("/api/auth/change-password", "post", "ChangeGctlPassword"),
            ("/api/auth/logout", "post", "GctlApiLogout"),
            ("/api/auth/me", "get", "GetGctlCurrentUser"),
            ("/api/auth/permissions", "get", "GetGctlPermissionCatalog"),
            ("/api/users", "get", "GetGctlUsers"),
            ("/api/users/{userId}", "get", "GetGctlUser"),
            ("/api/users", "post", "CreateGctlUser"),
            ("/api/users/{userId}", "put", "UpdateGctlUser"),
            ("/api/users/{userId}/status", "put", "SetGctlUserStatus"),
            ("/api/users/{userId}", "delete", "DeleteGctlUser"),
            ("/api/users/{userId}/roles", "post", "AssignGctlUserRole"),
            ("/api/users/{userId}/roles/{roleId}", "delete", "RemoveGctlUserRole"),
            ("/api/roles", "get", "GetGctlRoles"),
            ("/api/roles/{roleId}", "get", "GetGctlRole"),
            ("/api/roles", "post", "CreateGctlRole"),
            ("/api/roles/{roleId}", "put", "UpdateGctlRole"),
            ("/api/roles/{roleId}/active", "put", "SetGctlRoleActive"),
            ("/api/roles/{roleId}", "delete", "DeleteGctlRole"),
            ("/api/roles/{roleId}/permissions", "post", "AssignGctlRolePermission"),
            ("/api/roles/{roleId}/permissions/{permissionName}", "delete", "RemoveGctlRolePermission"),
            ("/api/audit/{id}", "get", "GetGctlAuditEvent"),
            ("/api/audit", "get", "SearchGctlAuditEvents")
        };

        foreach (var expected in expectedOperations)
        {
            Assert.True(
                paths.TryGetProperty(expected.Path, out var path),
                $"OpenAPI path {expected.Path} was not generated.");
            Assert.True(
                path.TryGetProperty(expected.Method, out var operation),
                $"OpenAPI operation {expected.Method.ToUpperInvariant()} {expected.Path} was not generated.");
            Assert.Equal(expected.OperationId, operation.GetProperty("operationId").GetString());
        }
    }

    [Fact]
    public async Task UnsafeApiRequest_WithoutAntiforgeryToken_ReturnsProblemDetails()
    {
        using var factory = new WebApplicationFactory<ApiAssemblyMarker>();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { userName = "nobody", password = "not-a-real-password", rememberMe = false });
        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.BadRequest,
            $"Expected a bad request, got {(int)response.StatusCode}: {body}");
        Assert.Contains("Anti-forgery validation failed.", body);
    }
}
