using GCTL.Core.ViewModels.PageBuilder;

namespace GCTL.Service.PageBuilder;

public interface IPageBuilderService
{
    Task<List<string>> GetDatabaseTablesAsync();
    Task<List<PageTableInfoDto>> GetDatabaseTablesWithScreenStatusAsync(string contentRootPath);
    Task<List<string>> GetTableColumnsAsync(string tableName);
    Task<(string PrimaryKey, List<PageFieldDto> Fields)> GetTableSchemaAsync(string tableName);
    Task<List<(string MenuId, string Title)>> GetParentMenusAsync();
    Task<PageGenerateResultDto> GenerateAsync(PageDefinitionDto definition, string contentRootPath, bool allowWriteAndSql);
    Task<List<SpInfoDto>> GetStoredProceduresAsync();
    Task<List<SpParameterDto>> GetStoredProcedureParametersAsync(string spName);
    Task<SpExecuteResultDto> ExecuteStoredProcedureAsync(SpExecuteRequestDto request);
    Task<PageDefinitionDto?> GetSavedDesignAsync(string tableName, string contentRootPath);
    Task SaveDesignAsync(PageDefinitionDto definition, string contentRootPath);
    Task<string> GetStoredProcedureDefinitionAsync(string spName);
    Task<(bool Success, string Message)> SaveOrUpdateStoredProcedureAsync(string sqlDefinition);
    Task<(bool Success, string Message, string SpName, string SpSql, string IndexSql)> CreateSpAndIndexesAsync(PageDefinitionDto definition, bool allowWriteAndSql);
    Task<(bool Success, string Message, string AlterSql)> AlterTableAsync(PageDefinitionDto definition, bool allowWriteAndSql);
}
