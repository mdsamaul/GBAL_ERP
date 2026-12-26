using GCTL.Core.ViewModels.Brand;

namespace GCTL.Service.Brand;

public interface IBrandService
{
    Task<(List<BrandSetupViewModel> Data, int TotalRecords)> GetPaginatedAsync(string? search, int page, int pageSize, string? sortColumn, string? sortDirection);
    Task<BrandSetupViewModel?> GetByIdAsync(string id);
    Task<(bool Success, string Message)> SaveAsync(BrandSetupViewModel model);
    Task<(bool Success, string Message)> DeleteAsync(List<string> ids, string? deletedBy, string? ip, string? mac);
}
