using Microsoft.AspNetCore.Identity;

namespace GCTL.Data.Identity;

public sealed class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
}
