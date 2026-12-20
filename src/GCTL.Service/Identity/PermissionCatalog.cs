using GCTL.Core.Identity;

namespace GCTL.Service.Identity;

public sealed class PermissionCatalog : IPermissionCatalog
{
    private readonly IReadOnlyCollection<PermissionDefinition> permissions;
    private readonly IReadOnlyDictionary<string, PermissionDefinition> permissionsByName;

    public PermissionCatalog(IEnumerable<IPermissionDefinitionProvider> providers)
    {
        permissions = Build(providers);
        permissionsByName = permissions.ToDictionary(
            permission => permission.Name,
            StringComparer.Ordinal);
    }

    public IReadOnlyCollection<PermissionDefinition> GetAll() => permissions;

    public PermissionDefinition? Find(string permissionName) =>
        permissionsByName.GetValueOrDefault(permissionName);

    private static IReadOnlyCollection<PermissionDefinition> Build(
        IEnumerable<IPermissionDefinitionProvider> providers)
    {
        var definitions = providers
            .SelectMany(provider => provider.GetPermissions())
            .OrderBy(permission => permission.Name, StringComparer.Ordinal)
            .ToArray();

        var duplicate = definitions
            .GroupBy(permission => permission.Name, StringComparer.Ordinal)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
        {
            throw new InvalidOperationException(
                $"Permission '{duplicate.Key}' is registered more than once.");
        }

        return Array.AsReadOnly(definitions);
    }
}
