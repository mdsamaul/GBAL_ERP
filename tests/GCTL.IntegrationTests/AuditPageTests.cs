using System.Net;
using GCTL.Core.Auditing;
using GCTL.Core.Identity;
using GCTL.Core.Pagination;
using GCTL.Service.Auditing;
using GCTL.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GCTL.IntegrationTests;

public sealed class AuditPageTests : IClassFixture<AuditPageApplicationFactory>
{
    private readonly HttpClient client;

    public AuditPageTests(AuditPageApplicationFactory factory)
    {
        client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task AuditIndex_RendersSearchFiltersAndReadOnlyEvents()
    {
        var response = await client.GetAsync("/Audit?Module=User");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Audit log", content);
        Assert.Contains("UserCreated", content);
        Assert.Contains("SampleUser", content);
        Assert.Contains("Module", content);
        Assert.Contains("href=\"/Audit\"", content);
    }

    [Fact]
    public async Task AuditDetails_RendersSafeEventMetadata()
    {
        var response = await client.GetAsync($"/Audit/Details/{AuditPageQueryService.Event.Id}");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(AuditPageQueryService.Event.CorrelationId, content);
        Assert.Contains("DisplayName", content);
        Assert.DoesNotContain("PasswordHash", content, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("SecurityStamp", content, StringComparison.OrdinalIgnoreCase);
    }
}

public sealed class AuditPageApplicationFactory : WebApplicationFactory<WebAssemblyMarker>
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
            services.AddSingleton<IPermissionResolver, AuditPagePermissionResolver>();
            services.RemoveAll<IAuditQueryService>();
            services.AddSingleton<IAuditQueryService, AuditPageQueryService>();
        });
    }
}

internal sealed class AuditPagePermissionResolver : IPermissionResolver
{
    private static readonly IReadOnlyCollection<string> permissions = Array.AsReadOnly(["Audit.View"]);

    public Task<IReadOnlyCollection<string>> GetPermissionsAsync(
        string userId,
        CancellationToken cancellationToken) =>
        Task.FromResult(userId == "integration-test-user" ? permissions : Array.Empty<string>());

    public Task<bool> HasPermissionAsync(
        string userId,
        string permissionName,
        CancellationToken cancellationToken) =>
        Task.FromResult(userId == "integration-test-user" && permissionName == "Audit.View");
}

internal sealed class AuditPageQueryService : IAuditQueryService
{
    public static readonly AuditEventSummary Event = new(
        Guid.Parse("51110b9c-9a9f-45bd-a109-8eaa6b10e8fa"),
        "integration-test-user",
        "UserCreated",
        "User",
        "SampleUser",
        "sample-user-id",
        new DateTimeOffset(2026, 12, 20, 10, 0, 0, TimeSpan.Zero),
        "test-correlation-id",
        "127.0.0.1",
        "[\"DisplayName\"]");

    public Task<AuditEventSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult<AuditEventSummary?>(id == Event.Id ? Event : null);

    public Task<PaginationResponse<AuditEventSummary>> SearchAsync(
        AuditSearchQuery query,
        PaginationRequest request,
        CancellationToken cancellationToken) =>
        Task.FromResult(PaginationResponse<AuditEventSummary>.Create(request, [Event], 1));
}
