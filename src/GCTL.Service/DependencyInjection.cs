using GCTL.Service.Time;
using GCTL.Core.Identity;
using GCTL.Service.Auditing;
using GCTL.Service.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace GCTL.Service;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IPermissionDefinitionProvider, BuiltInPermissionDefinitionProvider>();
        services.AddSingleton<IPermissionCatalog, PermissionCatalog>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IAccountEmailService, AccountEmailService>();
        services.AddScoped<IEmailConfirmationService, EmailConfirmationService>();
        services.AddScoped<IPasswordResetService, PasswordResetService>();
        services.AddScoped<IUserManagementService, UserManagementService>();
        services.AddScoped<IRoleManagementService, RoleManagementService>();
        services.AddScoped<IPermissionResolver, PermissionResolutionService>();
        services.AddScoped<IAuditQueryService, AuditQueryService>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        return services;
    }
}
