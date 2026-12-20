using GCTL.Core.Identity;
using GCTL.Service.Identity;

namespace GCTL.Service.Tests;

public sealed class PermissionCatalogTests
{
    [Fact]
    public void CatalogCombinesProvidersAndRejectsDuplicateNames()
    {
        var permission = new PermissionDefinition(
            "Inventory.Adjust",
            "Inventory",
            "Adjust",
            "Adjust inventory.");
        var catalog = new PermissionCatalog([new TestPermissionProvider([permission])]);

        Assert.Same(permission, catalog.Find(permission.Name));
        Assert.Single(catalog.GetAll());

        Assert.Throws<InvalidOperationException>(() => new PermissionCatalog(
        [
            new TestPermissionProvider([permission]),
            new TestPermissionProvider([permission])
        ]));
    }

    private sealed class TestPermissionProvider(
        IReadOnlyCollection<PermissionDefinition> permissions)
        : IPermissionDefinitionProvider
    {
        public IReadOnlyCollection<PermissionDefinition> GetPermissions() => permissions;
    }
}
