using GCTL.Core.Email;
using GCTL.Core.Errors;
using GCTL.Core.Identity;
using GCTL.Data.Identity;
using GCTL.Data.Persistence;
using GCTL.Service;
using GCTL.Service.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.WebUtilities;

namespace GCTL.IntegrationTests;

public sealed class AccountEmailFlowTests
{
    [Fact]
    public async Task ConfirmationAndPasswordReset_UseIdentityTokensWithoutExposingThemInResponses()
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.EnsureCreatedAsync();

        var users = scope.ServiceProvider.GetRequiredService<IUserManagementService>();
        var created = await users.CreateUserAsync(
            new NewIdentityUser(
                "recovery.user",
                "recovery.user@example.test",
                "Recovery User",
                null,
                null,
                "InitialPassword!42"),
            CancellationToken.None);
        Assert.True(created.IsSuccess);
        var user = created.Value!;

        var accountEmail = scope.ServiceProvider.GetRequiredService<IAccountEmailService>();
        var sender = scope.ServiceProvider.GetRequiredService<RecordingEmailSender>();
        var confirmation = await accountEmail.SendConfirmationEmailAsync(
            user.Id,
            CancellationToken.None);
        Assert.True(confirmation.IsSuccess);
        Assert.Single(sender.Messages);

        var confirmationLink = ExtractLink(sender.Messages[0]);
        Assert.StartsWith("https://erp.example.test/Account/ConfirmEmail?", confirmationLink, StringComparison.Ordinal);
        var confirmationQuery = QueryHelpers.ParseQuery(new Uri(confirmationLink).Query);
        Assert.Equal(user.Id, confirmationQuery["userId"]);
        Assert.False(sender.Messages[0].HtmlBody.Contains("InitialPassword!42", StringComparison.Ordinal));

        var confirmed = await accountEmail.ConfirmEmailAsync(
            user.Id,
            confirmationQuery["token"].ToString(),
            CancellationToken.None);
        Assert.True(confirmed.IsSuccess);
        Assert.True((await users.GetUserAsync(user.Id, CancellationToken.None))!.EmailConfirmed);

        Assert.True((await users.SetUserStatusAsync(
            "bootstrap-admin",
            user.Id,
            UserAccountStatus.Active,
            CancellationToken.None)).IsSuccess);
        var resetRequest = await accountEmail.RequestPasswordResetAsync(
            user.Email,
            CancellationToken.None);
        Assert.True(resetRequest.IsSuccess);
        Assert.Equal(2, sender.Messages.Count);

        var resetLink = ExtractLink(sender.Messages[1]);
        Assert.StartsWith("https://erp.example.test/Account/ResetPassword?", resetLink, StringComparison.Ordinal);
        var resetQuery = QueryHelpers.ParseQuery(new Uri(resetLink).Query);
        Assert.Equal(user.Id, resetQuery["userId"]);
        Assert.DoesNotContain("InitialPassword!42", sender.Messages[1].TextBody, StringComparison.Ordinal);

        var reset = await accountEmail.ResetPasswordAsync(
            user.Id,
            resetQuery["token"].ToString(),
            "ReplacementPassword!42",
            CancellationToken.None);
        Assert.True(reset.IsSuccess);

        var storedUser = await scope.ServiceProvider.GetRequiredService<UserManager<GCTLUser>>()
            .FindByIdAsync(user.Id);
        Assert.NotNull(storedUser);
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<GCTLUser>>();
        Assert.False(await userManager.CheckPasswordAsync(storedUser, "InitialPassword!42"));
        Assert.True(await userManager.CheckPasswordAsync(storedUser, "ReplacementPassword!42"));
    }

    [Fact]
    public async Task PublicEmailRequests_DoNotRevealWhetherAnAccountExists()
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.EnsureCreatedAsync();

        var accountEmail = scope.ServiceProvider.GetRequiredService<IAccountEmailService>();
        var sender = scope.ServiceProvider.GetRequiredService<RecordingEmailSender>();

        var unknownEmail = await accountEmail.RequestPasswordResetAsync(
            "missing@example.test",
            CancellationToken.None);
        var unknownConfirmation = await accountEmail.RequestEmailConfirmationAsync(
            "missing@example.test",
            CancellationToken.None);

        Assert.True(unknownEmail.IsSuccess);
        Assert.True(unknownConfirmation.IsSuccess);
        Assert.Empty(sender.Messages);

        var created = await scope.ServiceProvider.GetRequiredService<IUserManagementService>()
            .CreateUserAsync(
                new NewIdentityUser(
                    "pending.user",
                    "pending.user@example.test",
                    "Pending User",
                    null,
                    null,
                    "InitialPassword!42"),
                CancellationToken.None);
        Assert.True(created.IsSuccess);
        var pendingEmail = await accountEmail.RequestPasswordResetAsync(
            "pending.user@example.test",
            CancellationToken.None);
        Assert.True(pendingEmail.IsSuccess);
        Assert.Empty(sender.Messages);
    }

    [Fact]
    public async Task FailedEmailDelivery_IsReturnedForAdministrativeResend()
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.EnsureCreatedAsync();

        var created = await scope.ServiceProvider.GetRequiredService<IUserManagementService>()
            .CreateUserAsync(
                new NewIdentityUser(
                    "delivery.failure",
                    "delivery.failure@example.test",
                    "Delivery Failure",
                    null,
                    null,
                    "InitialPassword!42"),
                CancellationToken.None);
        Assert.True(created.IsSuccess);

        var sender = scope.ServiceProvider.GetRequiredService<RecordingEmailSender>();
        sender.Failure = GCTL.Core.Results.Result.Failure(new Error(
            "Email.DeliveryFailed",
            "Email could not be delivered."));

        var result = await scope.ServiceProvider.GetRequiredService<IAccountEmailService>()
            .SendConfirmationEmailAsync(created.Value!.Id, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Email.DeliveryFailed", result.Error?.Code);
    }

    private static string ExtractLink(EmailMessage message) =>
        message.TextBody.Split(' ', StringSplitOptions.RemoveEmptyEntries).Last();

    private static ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection();
        services
            .AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies();
        services.AddApplicationServices();
        services.AddAuthorization();
        services.Configure<AccountEmailOptions>(options =>
            options.PublicBaseUrl = "https://erp.example.test");
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Server=(local);Database=GctlAccountEmailTests"
            })
            .Build();
        services.AddData(configuration);
        services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
        services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
        services.RemoveAll<ApplicationDbContext>();
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.RemoveAll<IEmailSender>();
        services.AddSingleton<RecordingEmailSender>();
        services.AddSingleton<IEmailSender>(provider =>
            provider.GetRequiredService<RecordingEmailSender>());
        services.Configure<DataProtectionTokenProviderOptions>(options =>
            options.TokenLifespan = TimeSpan.FromHours(2));
        return services.BuildServiceProvider();
    }

    private sealed class RecordingEmailSender : IEmailSender
    {
        public List<EmailMessage> Messages { get; } = [];
        public GCTL.Core.Results.Result? Failure { get; set; }

        public Task<GCTL.Core.Results.Result> SendAsync(
            EmailMessage message,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (Failure is not null)
            {
                return Task.FromResult(Failure);
            }

            Messages.Add(message);
            return Task.FromResult(GCTL.Core.Results.Result.Success());
        }
    }
}
