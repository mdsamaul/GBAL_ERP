using Microsoft.AspNetCore.Authorization;

namespace GCTL.Service.Identity;

public sealed record PermissionRequirement(string PermissionName) : IAuthorizationRequirement;
