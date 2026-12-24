using GCTL.Core.ViewModels.PageBuilder;

namespace GCTL.Service.PageBuilder;

public interface IPageBuilderService
{
    Task<List<string>> GetDatabaseTablesAsync();
    Task<List<string>> GetTableColumnsAsync(string tableName);
    Task<(string PrimaryKey, List<PageFieldDto> Fields)> GetTableSchemaAsync(string tableName);
    Task<List<(string MenuId, string Title)>> GetParentMenusAsync();
    Task<PageGenerateResultDto> GenerateAsync(PageDefinitionDto definition, string contentRootPath, bool allowWriteAndSql);
}
