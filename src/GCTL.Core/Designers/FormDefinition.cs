namespace GCTL.Core.Designers;

public sealed record FormDefinition : IDesignerDefinition
{
    public FormDefinition(
        Guid id,
        string name,
        int version,
        IEnumerable<FieldDefinition> fields,
        IEnumerable<FormSection> sections)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Designer definition ID cannot be empty.", nameof(id));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(sections);

        if (version < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(version));
        }

        var fieldList = fields.ToArray();
        var sectionList = sections.ToArray();
        if (fieldList.Any(field => field is null))
        {
            throw new ArgumentException("Designer fields cannot contain null entries.", nameof(fields));
        }

        if (sectionList.Any(section => section is null))
        {
            throw new ArgumentException("Form sections cannot contain null entries.", nameof(sections));
        }

        var fieldKeys = fieldList.Select(field => field.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (fieldKeys.Count != fieldList.Length)
        {
            throw new ArgumentException("Designer field keys must be unique.", nameof(fields));
        }

        var sectionKeys = sectionList.Select(section => section.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (sectionKeys.Count != sectionList.Length)
        {
            throw new ArgumentException("Form section keys must be unique.", nameof(sections));
        }

        var placedFieldKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var section in sectionList)
        {
            foreach (var fieldKey in section.FieldKeys)
            {
                if (!fieldKeys.Contains(fieldKey))
                {
                    throw new ArgumentException(
                        $"Form section '{section.Key}' references unknown field '{fieldKey}'.",
                        nameof(sections));
                }

                if (!placedFieldKeys.Add(fieldKey))
                {
                    throw new ArgumentException(
                        $"Field '{fieldKey}' cannot be placed in more than one section.",
                        nameof(sections));
                }
            }
        }

        Id = id;
        Name = name.Trim();
        Version = version;
        Fields = Array.AsReadOnly(fieldList);
        Sections = Array.AsReadOnly(sectionList);
    }

    public Guid Id { get; }
    public string Name { get; }
    public int Version { get; }
    public IReadOnlyList<FieldDefinition> Fields { get; }
    public IReadOnlyList<FormSection> Sections { get; }
}
