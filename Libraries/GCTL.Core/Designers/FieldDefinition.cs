namespace GCTL.Core.Designers;

public sealed record FieldDefinition
{
    public FieldDefinition(
        string key,
        DesignerFieldType type,
        FieldDisplayConfiguration display,
        FieldValidationMetadata? validation = null,
        bool isVisible = true,
        bool isReadOnly = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(display);

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }

        Key = key.Trim();
        Type = type;
        Display = display;
        Validation = validation ?? new FieldValidationMetadata();
        IsVisible = isVisible;
        IsReadOnly = isReadOnly;
    }

    public string Key { get; }
    public DesignerFieldType Type { get; }
    public FieldDisplayConfiguration Display { get; }
    public FieldValidationMetadata Validation { get; }
    public bool IsVisible { get; }
    public bool IsReadOnly { get; }
}
