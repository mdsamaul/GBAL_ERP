using System.Net;
using System.Text.RegularExpressions;
using GCTL.Core.Identity;
using GCTL.Data.Identity;
using GCTL.Data.Persistence;
using GCTL.Web;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GCTL.IntegrationTests;

public sealed class InitialAccountBootstrapTests
{
    [Fact]
    public async Task DevelopmentBootstrap_CreatesOnlyTheFirstConfirmedSuperAdmin()
    {
        using var factory = new BootstrapWebApplicationFactory();
        using var scope = factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.EnsureCreatedAsync();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        var setup = await client.GetAsync("/Account/Setup");
        Assert.Equal(HttpStatusCode.OK, setup.StatusCode);
        var token = ExtractAntiforgeryToken(await setup.Content.ReadAsStringAsync());
        var create = await client.PostAsync(
            "/Account/Setup",
            new FormUrlEncodedContent(
            [
                new KeyValuePair<string, string>("DisplayName", "Bootstrap Administrator"),
                new KeyValuePair<string, string>("UserName", "bootstrap.admin"),
                new KeyValuePair<string, string>("Email", "bootstrap@example.test"),
                new KeyValuePair<string, string>("Password", "BootstrapPassword!42"),
                new KeyValuePair<string, string>("ConfirmPassword", "BootstrapPassword!42"),
                new KeyValuePair<string, string>("__RequestVerificationToken", token)
            ]));

        Assert.Equal(HttpStatusCode.Redirect, create.StatusCode);
        Assert.Equal("/Home/Index", create.Headers.Location?.ToString());

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<GCTLUser>>();
        var user = await userManager.FindByNameAsync("bootstrap.admin");
        Assert.NotNull(user);
        Assert.Equal(UserAccountStatus.Active, user.Status);
        Assert.True(user.EmailConfirmed);
        Assert.True(await userManager.CheckPasswordAsync(user, "BootstrapPassword!42"));
        Assert.True(await userManager.IsInRoleAsync(user, IdentitySystemRoles.SuperAdmin));

        var secondSetup = await client.GetAsync("/Account/Setup");
        Assert.Equal(HttpStatusCode.Redirect, secondSetup.StatusCode);
        Assert.Equal("/Account/Login", secondSetup.Headers.Location?.AbsolutePath);
        var dashboard = await client.GetAsync("/Home/Index");
        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
    }

    private static string ExtractAntiforgeryToken(string html)
    {
        var match = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success, "The bootstrap form did not render an antiforgery token.");
        return match.Groups[1].Value;
    }
}

public sealed class BootstrapWebApplicationFactory : WebApplicationFactory<WebAssemblyMarker>
{
    private readonly string databaseName = $"GctlBootstrapTests-{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Server=(local);Database=GctlBootstrapTests"
            }));
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IStartupFilter, LoopbackRequestStartupFilter>();
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(databaseName));
        });
    }
}

internal sealed class LoopbackRequestStartupFilter : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) =>
        application =>
        {
            application.Use(async (context, nextMiddleware) =>
            {
                context.Connection.RemoteIpAddress = IPAddress.Loopback;
                await nextMiddleware();
            });
            next(application);
        };
}
