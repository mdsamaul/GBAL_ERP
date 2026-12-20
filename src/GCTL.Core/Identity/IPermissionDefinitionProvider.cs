namespace GCTL.Core.Identity;

public interface IPermissionDefinitionProvider
{
    IReadOnlyCollection<PermissionDefinition> GetPermissions();
}
