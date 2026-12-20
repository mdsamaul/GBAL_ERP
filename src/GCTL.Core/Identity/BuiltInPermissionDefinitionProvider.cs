namespace GCTL.Core.Identity;

public sealed class BuiltInPermissionDefinitionProvider : IPermissionDefinitionProvider
{
    private static readonly IReadOnlyCollection<PermissionDefinition> permissions = Array.AsReadOnly<PermissionDefinition>(
    [
        new("User.View", "User", "View", "View user accounts."),
        new("User.Create", "User", "Create", "Create user accounts."),
        new("User.Update", "User", "Update", "Update user profiles and status."),
        new("User.Delete", "User", "Delete", "Delete user accounts."),
        new("User.AssignRole", "User", "AssignRole", "Assign and remove user roles."),
        new("Role.View", "Role", "View", "View roles and permissions."),
        new("Role.Create", "Role", "Create", "Create roles."),
        new("Role.Update", "Role", "Update", "Update role metadata."),
        new("Role.Delete", "Role", "Delete", "Delete unprotected roles."),
        new("Role.AssignPermission", "Role", "AssignPermission", "Assign and remove role permissions."),
        new("Product.View", "Product", "View", "View product records."),
        new("Product.Create", "Product", "Create", "Create product records."),
        new("Product.Update", "Product", "Update", "Update product records."),
        new("Product.Delete", "Product", "Delete", "Delete product records."),
        new("Product.Approve", "Product", "Approve", "Approve product records."),
        new("Inventory.View", "Inventory", "View", "View inventory records."),
        new("Inventory.Adjust", "Inventory", "Adjust", "Adjust inventory balances."),
        new("Purchase.View", "Purchase", "View", "View purchase records."),
        new("Purchase.Create", "Purchase", "Create", "Create purchase records."),
        new("Purchase.Approve", "Purchase", "Approve", "Approve purchase records."),
        new("Audit.View", "Audit", "View", "Search audit events."),
        new("Audit.Export", "Audit", "Export", "Export audit events.")
    ]);

    public IReadOnlyCollection<PermissionDefinition> GetPermissions() => permissions;
}
