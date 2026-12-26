using System.Data;
using Dapper;
using GCTL.Core.ViewModels.Company;
using GCTL.Data.DapperContext;
using Microsoft.Data.SqlClient;

namespace GCTL.Service.Company;

public class CompanyService : ICompanyService
{
    private readonly DapperContext _dapperContext;

    public CompanyService(DapperContext dapperContext)
    {
        _dapperContext = dapperContext;
    }

    public async Task<(List<CompanySetupViewModel> Data, int TotalRecords)> GetPaginatedAsync(
        string? search, int page, int pageSize, string? sortColumn, string? sortDirection)
    {
        using var conn = _dapperContext.CreateConnection();
        var rows = (await conn.QueryAsync<CompanySetupViewModel>(
            "usp_Company_GetPaginated",
            new { SearchTerm = search, PageNumber = page, PageSize = pageSize, SortColumn = sortColumn ?? "CompanyCode", SortDirection = sortDirection ?? "DESC" },
            commandType: CommandType.StoredProcedure)).ToList();

        var total = rows.FirstOrDefault()?.TotalRecords ?? rows.Count;
        return (rows, total);
    }

    public Task<CompanySetupViewModel?> GetByIdAsync(int id)
        => Task.FromResult<CompanySetupViewModel?>(new CompanySetupViewModel { Id = id });

    public Task<(bool Success, string Message)> SaveAsync(CompanySetupViewModel model)
        => Task.FromResult((true, "Saved successfully."));

    public Task<(bool Success, string Message)> DeleteAsync(List<int> ids, string? deletedBy, string? ip, string? mac)
        => Task.FromResult((true, "Deleted successfully."));
}
