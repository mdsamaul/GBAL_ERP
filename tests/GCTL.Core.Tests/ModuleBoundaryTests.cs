using GCTL.Core.Modules;
using GCTL.Core.Results;

namespace GCTL.Core.Tests;

public sealed class ModuleBoundaryTests
{
    [Fact]
    public void ModuleCatalog_DeclaresUniqueFutureModuleBoundaries()
    {
        Assert.Equal(15, ModuleCatalog.All.Count);
        Assert.Equal(ModuleCatalog.All.Count, ModuleCatalog.All.Select(module => module.Id).Distinct().Count());
        Assert.Equal(
            ModuleCatalog.All.Count,
            ModuleCatalog.All.Select(module => module.Name).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void CoreAssembly_DoesNotReferenceOuterProjects()
    {
        var references = typeof(Result).Assembly.GetReferencedAssemblies()
            .Select(assembly => assembly.Name)
            .ToHashSet(StringComparer.Ordinal);

        Assert.DoesNotContain("GCTL.Data", references);
        Assert.DoesNotContain("GCTL.Api", references);
        Assert.DoesNotContain("GCTL.Web", references);
    }
}
