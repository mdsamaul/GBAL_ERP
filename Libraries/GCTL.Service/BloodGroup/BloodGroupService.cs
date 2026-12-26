using System.Data;
using Dapper;
using GCTL.Core.ViewModels.BloodGroup;
using GCTL.Data.DapperContext;
using Microsoft.Data.SqlClient;

namespace GCTL.Service.BloodGroup;

public class BloodGroupService : IBloodGroupService
{
    private readonly DapperContext _dapperContext;

    public BloodGroupService(DapperContext dapperContext)
    {
        _dapperContext = dapperContext;
    }

    public async Task<(List<BloodGroupSetupViewModel> Data, int TotalRecords)> GetPaginatedAsync(
        string? search, int page, int pageSize, string? sortColumn, string? sortDirection)
    {
        using var conn = _dapperContext.CreateConnection();
        var rows = (await conn.QueryAsync<BloodGroupSetupViewModel>(
            "dbo.usp_BloodGroup_GetPaginated",
            new { SearchTerm = search, PageNumber = page, PageSize = pageSize, SortColumn = sortColumn ?? "BloodGroupCode", SortDirection = sortDirection ?? "DESC" },
            commandType: CommandType.StoredProcedure)).ToList();

        var total = rows.FirstOrDefault()?.TotalRecords ?? rows.Count;
        return (rows, total);
    }

    public async Task<BloodGroupSetupViewModel?> GetByIdAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        using var conn = _dapperContext.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<BloodGroupSetupViewModel>(
            "SELECT TOP 1 CAST([BloodGroupCode] AS NVARCHAR(100)) AS PrimaryKeyValue, * FROM [dbo].[HRM_Def_BloodGroup] WITH (NOLOCK) WHERE CAST([BloodGroupCode] AS NVARCHAR(100)) = @Id",
            new { Id = id.Trim() });
    }

    public async Task<(bool Success, string Message)> SaveAsync(BloodGroupSetupViewModel model)
    {
        try
        {
            using var conn = _dapperContext.CreateConnection();
            if (conn is SqlConnection sqlConn) await sqlConn.OpenAsync();

            var key = model.PrimaryKeyValue?.Trim();
            var exists = !string.IsNullOrEmpty(key) && await conn.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM [dbo].[HRM_Def_BloodGroup] WHERE CAST([BloodGroupCode] AS NVARCHAR(100)) = @Id",
                new { Id = key }) > 0;

            var identityCols = (await conn.QueryAsync<string>(
                "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @Tbl AND COLUMNPROPERTY(OBJECT_ID(@Tbl), COLUMN_NAME, 'IsIdentity') = 1",
                new { Tbl = "HRM_Def_BloodGroup" })).ToHashSet(StringComparer.OrdinalIgnoreCase);

            var pkIsIdentity = identityCols.Contains("BloodGroupCode");
            var editableCols = new[] { "autoId", "BloodGroup", "banglaBloodGroup" }.Where(c => !identityCols.Contains(c)).ToList();

            if (exists)
            {
                if (editableCols.Count == 0) return (true, "Updated successfully.");
                var setClause = string.Join(", ", editableCols.Select(c => $"[{c}] = @{c}"));
                await conn.ExecuteAsync(
                    $"UPDATE [dbo].[HRM_Def_BloodGroup] SET {setClause}, [ModifyDate] = GETDATE() WHERE CAST([BloodGroupCode] AS NVARCHAR(100)) = @PrimaryKeyValue",
                    model);
                return (true, "Updated successfully.");
            }

            var p = new DynamicParameters(model);
            var insertCols = new List<string>();
            var insertVals = new List<string>();
            if (!pkIsIdentity)
            {
                var maxCode = await conn.ExecuteScalarAsync<int?>(
                    "SELECT MAX(TRY_CAST([BloodGroupCode] AS INT)) FROM [dbo].[HRM_Def_BloodGroup]") ?? 0;
                var nextCode = (maxCode + 1).ToString("D2");
                p.Add("GeneratedPk", nextCode);
                insertCols.Add("[BloodGroupCode]");
                insertVals.Add("@GeneratedPk");
            }
            foreach (var c in editableCols)
            {
                insertCols.Add($"[{c}]");
                insertVals.Add($"@{c}");
            }
            insertCols.Add("[LDate]");
            insertVals.Add("GETDATE()");

            await conn.ExecuteAsync(
                $"INSERT INTO [dbo].[HRM_Def_BloodGroup] ({string.Join(", ", insertCols)}) VALUES ({string.Join(", ", insertVals)})",
                p);
            return (true, "Saved successfully.");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public async Task<(bool Success, string Message)> DeleteAsync(List<string> ids, string? deletedBy, string? ip, string? mac)
    {
        if (ids == null || ids.Count == 0) return (false, "No items selected.");
        using var conn = _dapperContext.CreateConnection();
        await conn.ExecuteAsync("DELETE FROM [dbo].[HRM_Def_BloodGroup] WHERE CAST([BloodGroupCode] AS NVARCHAR(100)) IN @Ids", new { Ids = ids });
        return (true, "Deleted successfully.");
    }
}
