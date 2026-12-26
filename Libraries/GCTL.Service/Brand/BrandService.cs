using System.Data;
using Dapper;
using GCTL.Core.ViewModels.Brand;
using GCTL.Data.DapperContext;
using Microsoft.Data.SqlClient;

namespace GCTL.Service.Brand;

public class BrandService : IBrandService
{
    private readonly DapperContext _dapperContext;

    public BrandService(DapperContext dapperContext)
    {
        _dapperContext = dapperContext;
    }

    public async Task<(List<BrandSetupViewModel> Data, int TotalRecords)> GetPaginatedAsync(
        string? search, int page, int pageSize, string? sortColumn, string? sortDirection)
    {
        using var conn = _dapperContext.CreateConnection();
        var rows = (await conn.QueryAsync<BrandSetupViewModel>(
            "usp_Brand_GetPaginated",
            new { SearchTerm = search, PageNumber = page, PageSize = pageSize, SortColumn = sortColumn ?? "AutoId", SortDirection = sortDirection ?? "DESC" },
            commandType: CommandType.StoredProcedure)).ToList();

        var total = rows.FirstOrDefault()?.TotalRecords ?? rows.Count;
        return (rows, total);
    }

    public async Task<BrandSetupViewModel?> GetByIdAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        using var conn = _dapperContext.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<BrandSetupViewModel>(
            "SELECT TOP 1 CAST([AutoId] AS NVARCHAR(100)) AS PrimaryKeyValue, * FROM [dbo].[Inv_Def_Brand] WITH (NOLOCK) WHERE CAST([AutoId] AS NVARCHAR(100)) = @Id",
            new { Id = id.Trim() });
    }

    public async Task<(bool Success, string Message)> SaveAsync(BrandSetupViewModel model)
    {
        using var conn = _dapperContext.CreateConnection();
        var key = model.PrimaryKeyValue?.Trim();
        var exists = !string.IsNullOrEmpty(key) && await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM [dbo].[Inv_Def_Brand] WHERE CAST([AutoId] AS NVARCHAR(100)) = @Id",
            new { Id = key }) > 0;

        if (exists)
        {
            await conn.ExecuteAsync(
                "UPDATE [dbo].[Inv_Def_Brand] SET [BrandName] = @BrandName, [CompanyCode] = @CompanyCode, [ModifyDate] = GETDATE() WHERE CAST([AutoId] AS NVARCHAR(100)) = @PrimaryKeyValue",
                model);
            return (true, "Updated successfully.");
        }

        await conn.ExecuteAsync(
            "INSERT INTO [dbo].[Inv_Def_Brand] ([BrandName], [CompanyCode], [LDate]) VALUES (@BrandName, @CompanyCode, GETDATE())",
            model);
        return (true, "Saved successfully.");
    }

    public async Task<(bool Success, string Message)> DeleteAsync(List<string> ids, string? deletedBy, string? ip, string? mac)
    {
        if (ids == null || ids.Count == 0) return (false, "No items selected.");
        using var conn = _dapperContext.CreateConnection();
        await conn.ExecuteAsync("DELETE FROM [dbo].[Inv_Def_Brand] WHERE CAST([AutoId] AS NVARCHAR(100)) IN @Ids", new { Ids = ids });
        return (true, "Deleted successfully.");
    }
}
