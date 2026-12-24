namespace GCTL.Core.Designers;

public interface IDesignerDefinition
{
    Guid Id { get; }
    string Name { get; }
    int Version { get; }
}
