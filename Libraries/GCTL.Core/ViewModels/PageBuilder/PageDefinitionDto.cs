namespace GCTL.Core.ViewModels.PageBuilder;

public class PageDefinitionDto : BaseViewModel
{
    public string ModuleName { get; set; } = string.Empty;
    public new string PageTitle { get; set; } = string.Empty;
    public string TableName { get; set; } = string.Empty;
    public string PrimaryKeyColumn { get; set; } = "AutoId";
    public string? MenuParentId { get; set; } = "0";
    public string MenuTitle { get; set; } = string.Empty;
    public string MenuIcon { get; set; } = "fas fa-layer-group";
    public bool CreateMenu { get; set; } = true;
    public bool ExecuteSqlOnDb { get; set; } = false;
    public bool AllowAlterExistingTable { get; set; } = false;
    public bool WriteFilesToProject { get; set; } = false;
    public string QueryMode { get; set; } = "SP"; // SP or LINQ
    public string? StoredProcedureName { get; set; }
    public bool HasSavedDesign { get; set; }

    // Grid Layout & Styling
    public string GridPosition { get; set; } = "Right"; // Right or Bottom
    public bool PkIsEditLink { get; set; } = true;
    public string PkHeadAlign { get; set; } = "center";
    public string PkBodyAlign { get; set; } = "center";
    public string GridHeaderAlign { get; set; } = "left";
    public string GridBodyAlign { get; set; } = "left";
    public bool GridHeaderBold { get; set; } = true;
    public bool GridHeaderItalic { get; set; } = false;
    public string GridHeaderTextColor { get; set; } = "#0f172a";
    public string GridHeaderBgType { get; set; } = "Solid"; // Solid or Gradient
    public string GridHeaderBgColor { get; set; } = "#f8fafc";
    public string GridHeaderGradientEnd { get; set; } = "#e2e8f0";

    public List<PageFieldDto> Fields { get; set; } = new();
    public List<PageJoinDto> Joins { get; set; } = new();
    public List<PageComputedColumnDto> ComputedColumns { get; set; } = new();
}

public class PageFieldDto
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
    public bool ShowQuickAddPlus { get; set; }
    public bool IsReadOnly { get; set; }
    public bool IsHidden { get; set; }
    public int SortOrder { get; set; }
    public int ColWidth { get; set; } = 6; // Bootstrap 1-12
    public int HeightPx { get; set; } = 36;
    public string GridHeadAlign { get; set; } = "left"; // left, center, right
    public string GridBodyAlign { get; set; } = "left"; // left, center, right
    public bool IsEditLink { get; set; } = false;
}

public class SpUpdateRequestDto
{
    public string ProcedureName { get; set; } = string.Empty;
    public string SqlDefinition { get; set; } = string.Empty;
}

public class PageTableInfoDto
{
    public string TableName { get; set; } = string.Empty;
    public bool HasScreen { get; set; }
    public string? ScreenName { get; set; }
    public int ColumnCount { get; set; }
}

public class SpInfoDto
{
    public string SchemaName { get; set; } = "dbo";
    public string ProcedureName { get; set; } = string.Empty;
    public string FullName => $"{SchemaName}.{ProcedureName}";
}

public class SpParameterDto
{
    public string Name { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public bool IsOutput { get; set; }
    public string? Value { get; set; }
}

public class SpExecuteRequestDto
{
    public string ProcedureName { get; set; } = string.Empty;
    public List<SpParameterDto> Parameters { get; set; } = new();
}

public class SpExecuteResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public long ElapsedMs { get; set; }
    public List<string> Columns { get; set; } = new();
    public List<Dictionary<string, object?>> Rows { get; set; } = new();
}

public class PageJoinDto
{
    public string JoinType { get; set; } = "LEFT JOIN"; // LEFT JOIN, INNER JOIN, RIGHT JOIN
    public string SourceAlias { get; set; } = "t"; // t (main table) or j1, j2...
    public string JoinTable { get; set; } = string.Empty;
    public string Alias { get; set; } = string.Empty;
    public string LocalColumn { get; set; } = string.Empty;
    public string ForeignColumn { get; set; } = string.Empty;
    public string SelectColumn { get; set; } = string.Empty;
    public string SelectAlias { get; set; } = string.Empty;
    public List<string> SelectColumns { get; set; } = new();
    public bool ShowInGrid { get; set; } = true;
}

public class PageComputedColumnDto
{
    public string ColumnName { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string DataType { get; set; } = "nvarchar(250)"; // nvarchar(250), decimal(18,2), int
    public string SqlExpression { get; set; } = string.Empty;
    public string? LinqExpression { get; set; }
    public bool ShowInGrid { get; set; } = true;
    public string GridHeadAlign { get; set; } = "left";
    public string GridBodyAlign { get; set; } = "left";
}

public class PageGenerateResultDto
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
