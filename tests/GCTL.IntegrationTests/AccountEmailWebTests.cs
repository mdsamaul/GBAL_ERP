using System.Net;
using System.Text.RegularExpressions;
using GCTL.Service.Identity;
using GCTL.Web;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GCTL.IntegrationTests;

public sealed class AccountEmailWebTests
{
    [Fact]
    public async Task RecoveryPagesRenderSecureFormsAndNoCacheTokenPages()
    {
        using var factory = new AccountEmailWebApplicationFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        var forgot = await client.GetAsync("/Account/ForgotPassword");
        var forgotHtml = await forgot.Content.ReadAsStringAsync();
        var confirmation = await client.GetAsync("/Account/ResendConfirmation");
        var reset = await client.GetAsync("/Account/ResetPassword?userId=test-user&token=test-token");

        Assert.Equal(HttpStatusCode.OK, forgot.StatusCode);
        Assert.Contains("name=\"__RequestVerificationToken\"", forgotHtml);
        Assert.Contains("Forgot your password?", await (await client.GetAsync("/Account/Login")).Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, confirmation.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reset.StatusCode);
        Assert.Equal("no-referrer", reset.Headers.GetValues("Referrer-Policy").Single());
        Assert.Contains("no-store", reset.Headers.CacheControl?.ToString() ?? string.Empty);
    }

    [Fact]
    public async Task ForgotPasswordPost_UsesAntiforgeryAndReturnsGenericConfirmation()
    {
        using var factory = new AccountEmailWebApplicationFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        var get = await client.GetAsync("/Account/ForgotPassword");
        var html = await get.Content.ReadAsStringAsync();
        var token = ExtractAntiforgeryToken(html);
        using var request = new HttpRequestMessage(HttpMethod.Post, "/Account/ForgotPassword")
        {
            Content = new FormUrlEncodedContent(
            [
                new KeyValuePair<string, string>("Email", "person@example.test"),
                new KeyValuePair<string, string>("__RequestVerificationToken", token)
            ])
        };

        var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/PasswordResetRequested", response.Headers.Location?.ToString());

        var service = factory.Services.GetRequiredService<FakeAccountEmailService>();
        Assert.Equal("person@example.test", service.RequestedResetEmail);
    }

    [Fact]
    public async Task BootstrapIsNotAvailableOutsideDevelopment()
    {
        using var factory = new WebApplicationFactory<WebAssemblyMarker>()
            .WithWebHostBuilder(builder => builder.UseEnvironment("Production"));
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var response = await client.GetAsync("/Account/Setup");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static string ExtractAntiforgeryToken(string html)
    {
        var match = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success, "The form did not render an antiforgery token.");
        return match.Groups[1].Value;
    }
}

public sealed class AccountEmailWebApplicationFactory : WebApplicationFactory<WebAssemblyMarker>
{
    private readonly FakeAccountEmailService fakeAccountEmailService = new();

    public FakeAccountEmailService FakeAccountEmailService => fakeAccountEmailService;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IAccountEmailService>();
            services.AddSingleton(fakeAccountEmailService);
            services.AddSingleton<IAccountEmailService>(fakeAccountEmailService);
        });
    }
}
