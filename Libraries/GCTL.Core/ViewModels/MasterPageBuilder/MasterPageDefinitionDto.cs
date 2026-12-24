namespace GCTL.Core.ViewModels.MasterPageBuilder;

public class MasterPageDefinitionDto
{
    public string ModuleName { get; set; } = string.Empty;
    public string PageTitle { get; set; } = string.Empty;
    public string TableName { get; set; } = string.Empty;
    public string PrimaryKeyColumn { get; set; } = "AutoId";
    public string? MenuParentId { get; set; } = "0";
    public string MenuTitle { get; set; } = string.Empty;
    public string MenuIcon { get; set; } = "fas fa-layer-group";
    public bool CreateMenu { get; set; } = true;
    public bool ExecuteSqlOnDb { get; set; } = false;
    public bool WriteFilesToProject { get; set; } = false;

    public List<MasterPageFieldDto> Fields { get; set; } = new();
    public List<MasterPageJoinDto> Joins { get; set; } = new();
}

public class MasterPageFieldDto
{
    public string ColumnName { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string SqlType { get; set; } = "nvarchar(150)";
    public string InputType { get; set; } = "Text"; // Text, Number, Decimal, Date, SingleDropdown, MultiDropdown, Checkbox, TextArea
    public bool IsRequired { get; set; }
    public bool ShowInGrid { get; set; } = true;
    public bool IsSearchable { get; set; } = true;
    public bool IsSortable { get; set; } = true;
    public string? LookupUrl { get; set; }
    public string? QuickAddUrl { get; set; }
}

public class MasterPageJoinDto
{
    public string JoinType { get; set; } = "LEFT JOIN"; // LEFT JOIN, INNER JOIN
    public string JoinTable { get; set; } = string.Empty;
    public string Alias { get; set; } = string.Empty;
    public string LocalColumn { get; set; } = string.Empty;
    public string ForeignColumn { get; set; } = string.Empty;
    public string SelectColumn { get; set; } = string.Empty;
    public string SelectAlias { get; set; } = string.Empty;
}

public class MasterPageGenerateResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string SqlScript { get; set; } = string.Empty;
    public string StoredProcedureScript { get; set; } = string.Empty;
    public string EntityCode { get; set; } = string.Empty;
    public string ViewModelCode { get; set; } = string.Empty;
    public string InterfaceCode { get; set; } = string.Empty;
    public string ServiceCode { get; set; } = string.Empty;
    public string ControllerCode { get; set; } = string.Empty;
    public string IndexViewCode { get; set; } = string.Empty;
    public string SetupViewCode { get; set; } = string.Empty;
    public string GridViewCode { get; set; } = string.Empty;
    public string JsCode { get; set; } = string.Empty;
    public List<string> WrittenFiles { get; set; } = new();
}
