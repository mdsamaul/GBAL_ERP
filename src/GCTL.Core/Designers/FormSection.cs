namespace GCTL.Core.Designers;

public sealed record FormSection
{
    public FormSection(string key, string title, IEnumerable<string> fieldKeys, int displayOrder = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(fieldKeys);

        if (displayOrder < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(displayOrder));
        }

        var normalizedFieldKeys = fieldKeys
            .Select(fieldKey =>
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(fieldKey);
                return fieldKey.Trim();
            })
            .ToArray();

        if (normalizedFieldKeys.Length == 0)
        {
            throw new ArgumentException("A form section must contain at least one field.", nameof(fieldKeys));
        }

        if (normalizedFieldKeys.Distinct(StringComparer.OrdinalIgnoreCase).Count() != normalizedFieldKeys.Length)
        {
            throw new ArgumentException("A form section cannot contain duplicate fields.", nameof(fieldKeys));
        }

        Key = key.Trim();
        Title = title.Trim();
        FieldKeys = Array.AsReadOnly(normalizedFieldKeys);
        DisplayOrder = displayOrder;
    }

    public string Key { get; }
    public string Title { get; }
    public IReadOnlyList<string> FieldKeys { get; }
    public int DisplayOrder { get; }
}
