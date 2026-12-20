using System.Net;
using System.Text.RegularExpressions;
using GCTL.Core.Identity;
using GCTL.Core.Pagination;
using GCTL.Core.Results;
using GCTL.Service.Identity;
using GCTL.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GCTL.IntegrationTests;

public sealed class RolesPageTests : IClassFixture<RolesPageApplicationFactory>
{
    private readonly HttpClient client;

    public RolesPageTests(RolesPageApplicationFactory factory)
    {
        client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task RolePermissionsPage_RendersPermissionMatrixAndRoleFilteredNavigation()
    {
        var response = await client.GetAsync("/Roles/Permissions/role-1");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Permissions: Employee", content);
        Assert.Contains("User.View", content);
        Assert.Contains("User.Create", content);
        Assert.Contains("Granted", content);
        Assert.Contains("Not granted", content);
        Assert.Contains("href=\"/Roles\"", content);
        Assert.DoesNotContain("href=\"/Users\"", content);
        Assert.Contains("name=\"__RequestVerificationToken\"", content);
    }

    [Fact]
    public async Task PermissionChange_RequiresAntiforgeryToken()
    {
        var response = await client.PostAsync(
            "/Roles/AssignPermission/role-1?permissionName=User.Create",
            new FormUrlEncodedContent([]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PermissionChange_WithAntiforgeryTokenReturnsToPermissionMatrix()
    {
        var pageResponse = await client.GetAsync("/Roles/Permissions/role-1");
        var page = await pageResponse.Content.ReadAsStringAsync();
        var tokenMatch = Regex.Match(
            page,
            "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(tokenMatch.Success, "The permission form did not render an antiforgery token.");

        var response = await client.PostAsync(
            "/Roles/AssignPermission/role-1?permissionName=User.Create",
            new FormUrlEncodedContent(
            [
                new KeyValuePair<string, string>(
                    "__RequestVerificationToken",
                    tokenMatch.Groups[1].Value)
            ]));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Roles/Permissions/role-1", response.Headers.Location?.ToString());
    }
}

public sealed class RolesPageApplicationFactory : WebApplicationFactory<WebAssemblyMarker>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = UsersPageAuthHandler.SchemeName;
                    options.DefaultChallengeScheme = UsersPageAuthHandler.SchemeName;
                })
                .AddScheme<AuthenticationSchemeOptions, UsersPageAuthHandler>(
                    UsersPageAuthHandler.SchemeName,
                    _ => { });
            services.RemoveAll<IPermissionResolver>();
            services.AddSingleton<IPermissionResolver, RolesPagePermissionResolver>();
            services.RemoveAll<IRoleManagementService>();
            services.AddSingleton<IRoleManagementService, RolesPageManagementService>();
        });
    }
}

internal sealed class RolesPagePermissionResolver : IPermissionResolver
{
    private static readonly IReadOnlyCollection<string> permissions =
        Array.AsReadOnly(["Role.View", "Role.AssignPermission"]);

    public Task<IReadOnlyCollection<string>> GetPermissionsAsync(
        string userId,
        CancellationToken cancellationToken) =>
        Task.FromResult(userId == "integration-test-user" ? permissions : Array.Empty<string>());

    public Task<bool> HasPermissionAsync(
        string userId,
        string permissionName,
        CancellationToken cancellationToken) =>
        Task.FromResult(
            userId == "integration-test-user" &&
            permissions.Contains(permissionName, StringComparer.Ordinal));
}

internal sealed class RolesPageManagementService : IRoleManagementService
{
    private static readonly IdentityRoleProfile role = new(
        "role-1",
        "Employee",
        true,
        false,
        false,
        Array.AsReadOnly(["User.View"]));

    public Task<PaginationResponse<IdentityRoleProfile>> GetRolesAsync(
        PaginationRequest request,
        CancellationToken cancellationToken) =>
        Task.FromResult(PaginationResponse<IdentityRoleProfile>.Create(request, [role], 1));

    public Task<IdentityRoleProfile?> GetRoleAsync(
        string roleId,
        CancellationToken cancellationToken) =>
        Task.FromResult(roleId == role.Id ? role : null);

    public Task<Result<IdentityRoleProfile>> CreateRoleAsync(
        string name,
        CancellationToken cancellationToken) =>
        Task.FromResult(Result<IdentityRoleProfile>.Success(role));

    public Task<Result<IdentityRoleProfile>> UpdateRoleAsync(
        string roleId,
        string name,
        CancellationToken cancellationToken) =>
        Task.FromResult(Result<IdentityRoleProfile>.Success(role));

    public Task<Result> SetRoleActiveAsync(
        string roleId,
        bool isActive,
        CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());

    public Task<Result> DeleteRoleAsync(string roleId, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());

    public Task<Result> AssignPermissionAsync(
        string actorUserId,
        string roleId,
        string permissionName,
        CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());

    public Task<Result> RemovePermissionAsync(
        string actorUserId,
        string roleId,
        string permissionName,
        CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());
}
