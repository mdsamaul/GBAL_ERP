namespace GCTL.Core.Identity;

public interface IPermissionCatalog
{
    IReadOnlyCollection<PermissionDefinition> GetAll();

    PermissionDefinition? Find(string permissionName);
}
