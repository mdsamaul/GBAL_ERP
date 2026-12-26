using GCTL.Core.ViewModels.Company;

namespace GCTL.Service.Company;

public interface ICompanyService
{
    Task<(List<CompanySetupViewModel> Data, int TotalRecords)> GetPaginatedAsync(string? search, int page, int pageSize, string? sortColumn, string? sortDirection);
    Task<CompanySetupViewModel?> GetByIdAsync(int id);
    Task<(bool Success, string Message)> SaveAsync(CompanySetupViewModel model);
    Task<(bool Success, string Message)> DeleteAsync(List<int> ids, string? deletedBy, string? ip, string? mac);
}
