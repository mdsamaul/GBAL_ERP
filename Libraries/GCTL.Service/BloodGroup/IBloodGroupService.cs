using GCTL.Core.ViewModels.BloodGroup;

namespace GCTL.Service.BloodGroup;

public interface IBloodGroupService
{
    Task<(List<BloodGroupSetupViewModel> Data, int TotalRecords)> GetPaginatedAsync(string? search, int page, int pageSize, string? sortColumn, string? sortDirection);
    Task<BloodGroupSetupViewModel?> GetByIdAsync(string id);
    Task<(bool Success, string Message)> SaveAsync(BloodGroupSetupViewModel model);
    Task<(bool Success, string Message)> DeleteAsync(List<string> ids, string? deletedBy, string? ip, string? mac);
}
