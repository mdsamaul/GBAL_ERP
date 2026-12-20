using GCTL.Core.Designers;

namespace GCTL.Core.Tests;

public sealed class DesignerMetadataTests
{
    [Fact]
    public void FormDefinition_AcceptsValidFieldsAndLayout()
    {
        var field = new FieldDefinition(
            "productName",
            DesignerFieldType.Text,
            new FieldDisplayConfiguration("Product name", columnSpan: 6),
            new FieldValidationMetadata(isRequired: true, maximumLength: 100));
        var form = new FormDefinition(
            Guid.NewGuid(),
            "Product",
            version: 1,
            [field],
            [new FormSection("details", "Details", ["productName"])]);

        Assert.Equal("Product", form.Name);
        Assert.Equal(DesignerFieldType.Text, form.Fields[0].Type);
        Assert.True(form.Fields[0].Validation.IsRequired);
        Assert.Equal("productName", form.Sections[0].FieldKeys[0]);
    }

    [Fact]
    public void FieldValidationMetadata_RejectsInconsistentRanges()
    {
        Assert.Throws<ArgumentException>(
            () => new FieldValidationMetadata(minimumLength: 10, maximumLength: 2));
        Assert.Throws<ArgumentException>(
            () => new FieldValidationMetadata(minimumValue: 9, maximumValue: 3));
    }

    [Fact]
    public void FormDefinition_RejectsDuplicateFieldsAndUnknownLayoutKeys()
    {
        var field = CreateField("code");
        var duplicateFields = new[] { field, CreateField("CODE") };
        var unknownFieldSection = new FormSection("details", "Details", ["missing"]);

        Assert.Throws<ArgumentException>(
            () => new FormDefinition(
                Guid.NewGuid(),
                "Invalid",
                1,
                duplicateFields,
                [new FormSection("one", "One", ["code"])]));
        Assert.Throws<ArgumentException>(
            () => new FormDefinition(Guid.NewGuid(), "Invalid", 1, [field], [unknownFieldSection]));
    }

    private static FieldDefinition CreateField(string key) =>
        new(key, DesignerFieldType.Text, new FieldDisplayConfiguration(key));
}
