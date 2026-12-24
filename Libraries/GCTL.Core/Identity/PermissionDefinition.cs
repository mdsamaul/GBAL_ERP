namespace GCTL.Core.Identity;

public sealed record PermissionDefinition
{
    public PermissionDefinition(string name, string module, string action, string description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(module);
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        if (module.Contains('.') ||
            action.Contains('.') ||
            module.Any(char.IsWhiteSpace) ||
            action.Any(char.IsWhiteSpace) ||
            !string.Equals(name, $"{module}.{action}", StringComparison.Ordinal))
        {
            throw new ArgumentException("Permission names must use the Module.Action format.", nameof(name));
        }

        Name = name;
        Module = module;
        Action = action;
        Description = description.Trim();
    }

    public string Name { get; }
    public string Module { get; }
    public string Action { get; }
    public string Description { get; }
}
