namespace GCTL.Data.Identity;

internal static class SystemRoleCatalog
{
    public const string SuperAdminId = "74f860ea-7d79-4c36-b7f2-4acdaf08d001";
    public const string AdministratorId = "74f860ea-7d79-4c36-b7f2-4acdaf08d002";

    public static readonly DateTimeOffset SeedTimestampUtc =
        new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public static readonly GCTLRole[] Roles =
    [
        CreateRole(SuperAdminId, "Super Admin", true),
        CreateRole(AdministratorId, "Administrator", true),
        CreateRole("74f860ea-7d79-4c36-b7f2-4acdaf08d003", "Management", false),
        CreateRole("74f860ea-7d79-4c36-b7f2-4acdaf08d004", "Department Manager", false),
        CreateRole("74f860ea-7d79-4c36-b7f2-4acdaf08d005", "Supervisor", false),
        CreateRole("74f860ea-7d79-4c36-b7f2-4acdaf08d006", "Employee", false),
        CreateRole("74f860ea-7d79-4c36-b7f2-4acdaf08d007", "Auditor", false)
    ];

    private static GCTLRole CreateRole(string id, string name, bool isProtected) =>
        new()
        {
            Id = id,
            Name = name,
            NormalizedName = name.ToUpperInvariant(),
            ConcurrencyStamp = $"gctl-system-role-{id}",
            IsSystemRole = true,
            IsProtected = isProtected,
            IsActive = true,
            CreatedAtUtc = SeedTimestampUtc
        };
}
