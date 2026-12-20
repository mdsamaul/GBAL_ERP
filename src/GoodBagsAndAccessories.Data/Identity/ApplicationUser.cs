using Microsoft.AspNetCore.Identity;

namespace GoodBagsAndAccessories.Data.Identity;

public sealed class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
}
