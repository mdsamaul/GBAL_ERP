using GCTL.Core.Identity;
using GCTL.Core.Pagination;

namespace GCTL.Web.Models;

public sealed record UsersIndexViewModel(
    PaginationResponse<IdentityUserProfile> UsersPage,
    string? SearchTerm,
    bool CanCreate,
    bool CanUpdate,
    bool CanDelete,
    bool CanAssignRoles);
