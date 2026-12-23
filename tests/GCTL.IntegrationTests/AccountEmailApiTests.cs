using System.Net;
using System.Net.Http.Json;
using GCTL.Api;
using GCTL.Core.Results;
using GCTL.Service.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GCTL.IntegrationTests;

public sealed class AccountEmailApiTests
{
    [Fact]
    public async Task EmailRequests_RequireAntiforgery_AndDoNotDiscloseAccountExistence()
    {
        using var factory = new AccountEmailApiApplicationFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        var noToken = await client.PostAsJsonAsync(
            "/api/auth/password-reset/request",
            new { Email = "person@example.test" });
        Assert.Equal(HttpStatusCode.BadRequest, noToken.StatusCode);

        var token = await GetAntiforgeryTokenAsync(client);
        var missingAccount = await PostEmailRequestAsync(
            client,
            token,
            "/api/auth/password-reset/request",
            "missing@example.test");
        var existingAccount = await PostEmailRequestAsync(
            client,
            token,
            "/api/auth/password-reset/request",
            "known@example.test");

        Assert.Equal(HttpStatusCode.Accepted, missingAccount.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, existingAccount.StatusCode);
        Assert.Equal(
            await missingAccount.Content.ReadAsStringAsync(),
            await existingAccount.Content.ReadAsStringAsync());
        Assert.DoesNotContain("known@example.test", await existingAccount.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task PasswordResetConfirm_ForwardsRequestTokenAndReturnsNoContent()
    {
        using var factory = new AccountEmailApiApplicationFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
        var token = await GetAntiforgeryTokenAsync(client);
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/password-reset/confirm")
        {
            Content = JsonContent.Create(new
            {
                UserId = "test-user",
                Token = "identity-reset-token",
                NewPassword = "ReplacementPassword!42"
            })
        };
        request.Headers.Add("X-CSRF-TOKEN", token);

        var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var workflow = factory.Services.GetRequiredService<FakeAccountEmailService>();
        Assert.Equal("test-user", workflow.ResetUserId);
        Assert.Equal("identity-reset-token", workflow.ResetToken);
        Assert.Equal("ReplacementPassword!42", workflow.NewPassword);
        Assert.DoesNotContain("identity-reset-token", await response.Content.ReadAsStringAsync());
    }

    private static async Task<string> GetAntiforgeryTokenAsync(HttpClient client)
    {
        var response = await client.GetFromJsonAsync<CsrfResponse>("/api/auth/csrf");
        Assert.NotNull(response);
        return response.RequestToken;
    }

    private static async Task<HttpResponseMessage> PostEmailRequestAsync(
        HttpClient client,
        string token,
        string path,
        string email)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = JsonContent.Create(new { Email = email })
        };
        request.Headers.Add("X-CSRF-TOKEN", token);
        return await client.SendAsync(request);
    }

    private sealed record CsrfResponse(string RequestToken);
}

public sealed class AccountEmailApiApplicationFactory : WebApplicationFactory<ApiAssemblyMarker>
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

public sealed class FakeAccountEmailService : IAccountEmailService
{
    public string? ResetUserId { get; private set; }
    public string? ResetToken { get; private set; }
    public string? NewPassword { get; private set; }
    public string? RequestedResetEmail { get; private set; }
    public Result ResetResult { get; set; } = Result.Success();

    public Task<Result> SendConfirmationEmailAsync(string userId, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());

    public Task<Result> RequestEmailConfirmationAsync(string email, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());

    public Task<Result> ConfirmEmailAsync(string userId, string token, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());

    public Task<Result> RequestPasswordResetAsync(string email, CancellationToken cancellationToken)
    {
        RequestedResetEmail = email;
        return Task.FromResult(Result.Success());
    }

    public Task<Result> ResetPasswordAsync(
        string userId,
        string token,
        string newPassword,
        CancellationToken cancellationToken)
    {
        ResetUserId = userId;
        ResetToken = token;
        NewPassword = newPassword;
        return Task.FromResult(ResetResult);
    }
}
