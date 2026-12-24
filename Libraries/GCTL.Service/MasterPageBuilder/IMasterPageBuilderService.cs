using GCTL.Core.ViewModels.MasterPageBuilder;

namespace GCTL.Service.MasterPageBuilder;

public interface IMasterPageBuilderService
{
    Task<List<string>> GetDatabaseTablesAsync();
    Task<List<string>> GetTableColumnsAsync(string tableName);
    Task<List<(string MenuId, string Title)>> GetParentMenusAsync();
    Task<MasterPageGenerateResultDto> GenerateAsync(MasterPageDefinitionDto definition, string contentRootPath, bool allowWriteAndSql);
}
