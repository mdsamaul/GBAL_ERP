namespace GCTL.Service.Identity;

public sealed class AccountEmailOptions
{
    public const string SectionName = "AccountEmail";

    public string PublicBaseUrl { get; set; } = string.Empty;
}
