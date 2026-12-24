namespace GCTL.Core.Identity;

public sealed record IdentityUserStatistics(
    long Total,
    long Active,
    long Inactive,
    long PendingActivation);
