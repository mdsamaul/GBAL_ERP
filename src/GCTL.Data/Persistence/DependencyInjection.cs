using GCTL.Core.Auditing;
using GCTL.Core.Email;
using GCTL.Core.Identity;
using GCTL.Data.Email;
using GCTL.Data.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GCTL.Data.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddData(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Configure ConnectionStrings:DefaultConnection before registering the data layer.");
        }

        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
        services.AddHttpContextAccessor();
        services.AddSingleton<TimeProvider>(TimeProvider.System);
        services.AddScoped<ICurrentActorAccessor, HttpCurrentActorAccessor>();

        services.AddIdentityCore<GCTLUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 12;
                options.Password.RequiredUniqueChars = 4;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.SignIn.RequireConfirmedEmail = true;
            })
            .AddRoles<GCTLRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();
        services.Configure<DataProtectionTokenProviderOptions>(options =>
            options.TokenLifespan = TimeSpan.FromHours(2));

        services.AddScoped<IIdentityManagementStore, IdentityManagementStore>();
        services.AddScoped<IIdentityAuthenticator, IdentityAuthenticator>();
        services.AddScoped<IEmailConfirmationTokenStore, IdentityEmailConfirmationTokenStore>();
        services.AddScoped<IPasswordResetTokenStore, IdentityPasswordResetTokenStore>();
        services.Configure<EmailSmtpOptions>(configuration.GetSection("Email:Smtp"));
        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddScoped<IAuditEventQueryStore, AuditEventQueryStore>();
        return services;
    }
}
