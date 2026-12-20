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
    public Task<IReadOnlyCollection<string>> GetPermissionsAsync(
        string userId,
        CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyCollection<string>>(
            userId == "integration-test-user" ? ["User.View"] : []);

    public Task<bool> HasPermissionAsync(
        string userId,
        string permissionName,
        CancellationToken cancellationToken) =>
        Task.FromResult(userId == "integration-test-user" && permissionName == "User.View");
}

internal sealed class UsersPageUserManagementService : IUserManagementService
{
    public Task<PaginationResponse<IdentityUserProfile>> GetUsersAsync(
        PaginationRequest request,
        CancellationToken cancellationToken)
    {
        IdentityUserProfile[] users =
        [
            new(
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
                ["Employee"])
        ];
        var items = request.PageNumber == 1 ? users : [];
        return Task.FromResult(PaginationResponse<IdentityUserProfile>.Create(request, items, users.Length));
    }

    public Task<IdentityUserProfile?> GetUserAsync(string userId, CancellationToken cancellationToken) =>
        throw new NotSupportedException();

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
