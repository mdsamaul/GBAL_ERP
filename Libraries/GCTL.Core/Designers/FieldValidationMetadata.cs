namespace GCTL.Core.Designers;

public sealed record FieldValidationMetadata
{
    public FieldValidationMetadata(
        bool isRequired = false,
        int? minimumLength = null,
        int? maximumLength = null,
        decimal? minimumValue = null,
        decimal? maximumValue = null,
        string? pattern = null)
    {
        if (minimumLength < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minimumLength));
        }

        if (maximumLength < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumLength));
        }

        if (minimumLength.HasValue && maximumLength.HasValue && minimumLength > maximumLength)
        {
            throw new ArgumentException("Minimum length cannot exceed maximum length.");
        }

        if (minimumValue.HasValue && maximumValue.HasValue && minimumValue > maximumValue)
        {
            throw new ArgumentException("Minimum value cannot exceed maximum value.");
        }

        IsRequired = isRequired;
        MinimumLength = minimumLength;
        MaximumLength = maximumLength;
        MinimumValue = minimumValue;
        MaximumValue = maximumValue;
        Pattern = string.IsNullOrWhiteSpace(pattern) ? null : pattern.Trim();
    }

    public bool IsRequired { get; }
    public int? MinimumLength { get; }
    public int? MaximumLength { get; }
    public decimal? MinimumValue { get; }
    public decimal? MaximumValue { get; }
    public string? Pattern { get; }
}
