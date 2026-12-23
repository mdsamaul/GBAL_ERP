using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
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
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GCTL.IntegrationTests;

public sealed class UsersPageTests : IClassFixture<UsersPageApplicationFactory>
{
    private readonly HttpClient client;

    public UsersPageTests(UsersPageApplicationFactory factory)
    {
        client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task UsersPage_RendersPersistedUsersAndNavigation()
    {
        var response = await client.GetAsync("/Users");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("sample.user", content);
        Assert.Contains("sample@example.test", content);
        Assert.Contains("Operations", content);
        Assert.Contains("Supervisor", content);
        Assert.Contains("href=\"/Users\"", content);
        Assert.DoesNotContain("href=\"/Roles\"", content);
    }

    [Fact]
    public async Task UserDetailsPage_RendersAssignedRolesAndSafeRoleAssignmentForm()
    {
        var response = await client.GetAsync("/Users/Details/sample-user-id");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Role assignments", content);
        Assert.Contains("Employee", content);
        Assert.Contains("Auditor", content);
        Assert.Contains("name=\"__RequestVerificationToken\"", content);
    }

    [Fact]
    public async Task UserCreatePage_RendersIdentityBackedAccountForm()
    {
        var response = await client.GetAsync("/Users/Create");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("name=\"UserName\"", content);
        Assert.Contains("name=\"Password\"", content);
        Assert.Contains("receive no role automatically", content);
    }

    [Fact]
    public async Task Dashboard_ShowsOnlyDatabaseMetricsAllowedByUserPermissions()
    {
        var response = await client.GetAsync("/Home/Index");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Total users", content);
        Assert.DoesNotContain("Total roles", content);
        Assert.DoesNotContain("Recent audit activity", content);
    }

    [Fact]
    public async Task UsersPage_RedirectsUnauthenticatedVisitorsToLogin()
    {
        using var factory = new WebApplicationFactory<WebAssemblyMarker>();
        using var unauthenticatedClient = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var response = await unauthenticatedClient.GetAsync("/Users");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task UsersPage_DeniesAuthenticatedVisitorsWithoutUserViewPermission()
    {
        using var factory = new AuthenticatedWebApplicationFactory();
        using var authenticatedClient = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var response = await authenticatedClient.GetAsync("/Users");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}

public sealed class UsersPageApplicationFactory : WebApplicationFactory<WebAssemblyMarker>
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
            services.AddSingleton<IPermissionResolver, UsersPagePermissionResolver>();
            services.RemoveAll<IUserManagementService>();
            services.AddSingleton<IUserManagementService, UsersPageUserManagementService>();
            services.RemoveAll<IRoleManagementService>();
            services.AddSingleton<IRoleManagementService, UsersPageRoleManagementService>();
        });
    }
}

public sealed class UsersPageAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "UsersPageTest";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "integration-test-user"),
            new Claim(ClaimTypes.Name, "integration-test-user")
        };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(principal, Scheme.Name)));
    }
}

internal sealed class UsersPagePermissionResolver : IPermissionResolver
{
    private static readonly IReadOnlyCollection<string> permissions = Array.AsReadOnly(
    [
        "User.View",
        "User.Create",
        "User.Update",
        "User.Delete",
        "User.AssignRole"
    ]);

    public Task<IReadOnlyCollection<string>> GetPermissionsAsync(
        string userId,
        CancellationToken cancellationToken) =>
        Task.FromResult(
            userId == "integration-test-user" ? permissions : Array.Empty<string>());

    public Task<bool> HasPermissionAsync(
        string userId,
        string permissionName,
        CancellationToken cancellationToken) =>
        Task.FromResult(
            userId == "integration-test-user" &&
            permissions.Contains(permissionName, StringComparer.Ordinal));
}

internal sealed class UsersPageUserManagementService : IUserManagementService
{
    private static readonly IdentityUserProfile profile = new(
        "sample-user-id",
        "sample.user",
        "sample@example.test",
        "Sample User",
        "Operations",
        "Supervisor",
        UserAccountStatus.Active,
        true,
        new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
        null,
        ["Employee"]);

    public Task<IdentityUserStatistics> GetUserStatisticsAsync(CancellationToken cancellationToken) =>
        Task.FromResult(new IdentityUserStatistics(8, 5, 2, 1));

    public Task<PaginationResponse<IdentityUserProfile>> GetUsersAsync(
        PaginationRequest request,
        CancellationToken cancellationToken)
    {
        IdentityUserProfile[] users = [profile];
        var items = request.PageNumber == 1 ? users : [];
        return Task.FromResult(PaginationResponse<IdentityUserProfile>.Create(request, items, users.Length));
    }

    public Task<IdentityUserProfile?> GetUserAsync(string userId, CancellationToken cancellationToken) =>
        Task.FromResult<IdentityUserProfile?>(userId == profile.Id ? profile : null);

    public Task<IdentityUserProfile?> GetUserByEmailAsync(
        string email,
        CancellationToken cancellationToken) =>
        Task.FromResult<IdentityUserProfile?>(
            string.Equals(email, profile.Email, StringComparison.OrdinalIgnoreCase) ? profile : null);

    public Task<Result<IdentityUserProfile>> CreateUserAsync(
        NewIdentityUser user,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<Result<IdentityUserProfile>> UpdateUserAsync(
        string userId,
        UpdateIdentityUser update,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<Result> SetUserStatusAsync(
        string actorUserId,
        string userId,
        UserAccountStatus status,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<Result> DeleteUserAsync(
        string actorUserId,
        string userId,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<Result> ChangePasswordAsync(
        string actorUserId,
        string userId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<Result> AssignRoleAsync(
        string actorUserId,
        string userId,
        string roleId,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<Result> RemoveRoleAsync(
        string actorUserId,
        string userId,
        string roleId,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();
}

internal sealed class UsersPageRoleManagementService : IRoleManagementService
{
    private static readonly IdentityRoleProfile[] roles =
    [
        new("employee-role-id", "Employee", true, true, false, ["User.View"]),
        new("auditor-role-id", "Auditor", true, true, false, ["Audit.View"])
    ];

    public Task<PaginationResponse<IdentityRoleProfile>> GetRolesAsync(
        PaginationRequest request,
        CancellationToken cancellationToken) =>
        Task.FromResult(PaginationResponse<IdentityRoleProfile>.Create(request, roles, roles.Length));

    public Task<IdentityRoleProfile?> GetRoleAsync(
        string roleId,
        CancellationToken cancellationToken) =>
        Task.FromResult(roles.FirstOrDefault(role => role.Id == roleId));

    public Task<Result<IdentityRoleProfile>> CreateRoleAsync(string name, CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<Result<IdentityRoleProfile>> UpdateRoleAsync(
        string roleId,
        string name,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<Result> SetRoleActiveAsync(
        string roleId,
        bool isActive,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<Result> DeleteRoleAsync(string roleId, CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<Result> AssignPermissionAsync(
        string actorUserId,
        string roleId,
        string permissionName,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<Result> RemovePermissionAsync(
        string actorUserId,
        string roleId,
        string permissionName,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();
}
