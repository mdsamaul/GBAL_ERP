namespace GCTL.Core.Designers;

public sealed record FieldDisplayConfiguration
{
    public FieldDisplayConfiguration(
        string label,
        string? placeholder = null,
        string? helpText = null,
        int columnSpan = 12,
        int displayOrder = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);

        if (columnSpan is < 1 or > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(columnSpan), "Column span must be between 1 and 12.");
        }

        if (displayOrder < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(displayOrder));
        }

        Label = label.Trim();
        Placeholder = NormalizeOptional(placeholder);
        HelpText = NormalizeOptional(helpText);
        ColumnSpan = columnSpan;
        DisplayOrder = displayOrder;
    }

    public string Label { get; }
    public string? Placeholder { get; }
    public string? HelpText { get; }
    public int ColumnSpan { get; }
    public int DisplayOrder { get; }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
