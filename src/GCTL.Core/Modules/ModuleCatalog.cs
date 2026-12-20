namespace GCTL.Core.Modules;

public static class ModuleCatalog
{
    private static readonly IReadOnlyList<ModuleDescriptor> modules = Array.AsReadOnly(
    [
        new ModuleDescriptor(ModuleId.Organization, "Organization"),
        new ModuleDescriptor(ModuleId.Administration, "Administration"),
        new ModuleDescriptor(ModuleId.Security, "Security"),
        new ModuleDescriptor(ModuleId.Product, "Product"),
        new ModuleDescriptor(ModuleId.Material, "Material"),
        new ModuleDescriptor(ModuleId.Supplier, "Supplier"),
        new ModuleDescriptor(ModuleId.Customer, "Customer"),
        new ModuleDescriptor(ModuleId.Purchase, "Purchase"),
        new ModuleDescriptor(ModuleId.Inventory, "Inventory"),
        new ModuleDescriptor(ModuleId.Production, "Production"),
        new ModuleDescriptor(ModuleId.Quality, "Quality"),
        new ModuleDescriptor(ModuleId.Sales, "Sales"),
        new ModuleDescriptor(ModuleId.Shipment, "Shipment"),
        new ModuleDescriptor(ModuleId.Finance, "Finance"),
        new ModuleDescriptor(ModuleId.Reports, "Reports")
    ]);

    public static IReadOnlyList<ModuleDescriptor> All => modules;
}
