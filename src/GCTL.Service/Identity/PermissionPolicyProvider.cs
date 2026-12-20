using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace GCTL.Service.Identity;

public sealed class PermissionPolicyProvider(IOptions<AuthorizationOptions> options)
    : IAuthorizationPolicyProvider
{
    public const string PolicyPrefix = "Permission:";
    private readonly DefaultAuthorizationPolicyProvider fallback = new(options);

    public static string For(string permissionName) => $"{PolicyPrefix}{permissionName}";

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (!policyName.StartsWith(PolicyPrefix, StringComparison.Ordinal))
        {
            return fallback.GetPolicyAsync(policyName);
        }

        var permissionName = policyName[PolicyPrefix.Length..];
        var policy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(new PermissionRequirement(permissionName))
            .Build();
        return Task.FromResult<AuthorizationPolicy?>(policy);
    }

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync() =>
        fallback.GetDefaultPolicyAsync();

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() =>
        fallback.GetFallbackPolicyAsync();
}
