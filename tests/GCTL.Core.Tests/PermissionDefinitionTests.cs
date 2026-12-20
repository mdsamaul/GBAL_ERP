using GCTL.Core.Identity;

namespace GCTL.Core.Tests;

public sealed class PermissionDefinitionTests
{
    [Fact]
    public void PermissionDefinition_RequiresSingleModuleActionIdentifier()
    {
        Assert.Equal("Inventory.Adjust", new PermissionDefinition(
            "Inventory.Adjust",
            "Inventory",
            "Adjust",
            "Adjust inventory.").Name);

        Assert.Throws<ArgumentException>(() => new PermissionDefinition(
            "Inventory.Adjust.Stock",
            "Inventory.Adjust",
            "Stock",
            "Invalid nested permission."));
        Assert.Throws<ArgumentException>(() => new PermissionDefinition(
            "Inventory.Adjust Stock",
            "Inventory",
            "Adjust Stock",
            "Invalid whitespace in identifier."));
    }
}
