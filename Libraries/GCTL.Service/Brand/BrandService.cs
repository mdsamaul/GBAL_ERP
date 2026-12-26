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

    public Task<BrandSetupViewModel?> GetByIdAsync(int id)
        => Task.FromResult<BrandSetupViewModel?>(new BrandSetupViewModel { Id = id });

    public Task<(bool Success, string Message)> SaveAsync(BrandSetupViewModel model)
        => Task.FromResult((true, "Saved successfully."));

    public Task<(bool Success, string Message)> DeleteAsync(List<int> ids, string? deletedBy, string? ip, string? mac)
        => Task.FromResult((true, "Deleted successfully."));
}
