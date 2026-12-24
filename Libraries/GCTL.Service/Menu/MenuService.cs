using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using GCTL.Core.Data;
using GCTL.Core.ViewModels.Menu;
using GCTL.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace GCTL.Service.Menu;

public class MenuService : IMenuService
{
    private readonly IRepository<CoreMenuTab> _menuRepository;
    private readonly IRepository<CoreAccessCode> _accessCodeRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IMemoryCache? _cache;

    public MenuService(
        IRepository<CoreMenuTab> menuRepository,
        IRepository<CoreAccessCode> accessCodeRepository,
        IHttpContextAccessor httpContextAccessor,
        IMemoryCache? cache = null)
    {
        _menuRepository = menuRepository;
        _accessCodeRepository = accessCodeRepository;
        _httpContextAccessor = httpContextAccessor;
        _cache = cache;
    }

    public async Task<List<MenuDto>> GetMenuTreeAsync()
    {
        List<MenuDto> cachedRoots;
        const string menuCacheKey = "MenuTree_AllTabs";

        if (_cache != null && _cache.TryGetValue(menuCacheKey, out List<MenuDto>? hit) && hit != null)
        {
            cachedRoots = hit;
        }
        else
        {
            var menuTabs = (await _menuRepository.GetAllAsync())
                .Where(m => m.ParentId != "075" && m.TableName != "DashboardTab" && m.TableName != "Tab")
                .OrderBy(m => m.OrderBy)
                .ToList();

            // Build a lookup dictionary keyed by MenuId.
            var lookup = menuTabs
                .GroupBy(m => m.MenuId)
                .ToDictionary(g => g.Key, g =>
                {
                    var m = g.First();
                    return new MenuDto
                    {
                        AutoId = m.AutoId,
                        MenuId = m.MenuId,
                        Title = m.Title,
                        ParentId = m.ParentId,
                        OrderBy = m.OrderBy,
                        ControllerName = m.ControllerName,
                        ViewName = m.ViewName,
                        Icon = m.Icon,
                        IsActive = true,
                        TableName = m.TableName,
                        Children = new List<MenuDto>()
                    };
                });

            // Assemble hierarchy
            var builtRoots = new List<MenuDto>();
            foreach (var dto in lookup.Values)
            {
                if (string.IsNullOrWhiteSpace(dto.ParentId) || !lookup.ContainsKey(dto.ParentId))
                {
                    builtRoots.Add(dto);
                }
                else
                {
                    var parent = lookup[dto.ParentId];
                    parent.Children.Add(dto);
                }
            }

            // Sort children recursively by OrderBy
            void SortChildren(List<MenuDto> items)
            {
                items.Sort((a, b) => a.OrderBy.CompareTo(b.OrderBy));
                foreach (var child in items)
                {
                    if (child.Children != null && child.Children.Any())
                        SortChildren(child.Children);
                }
            }
            SortChildren(builtRoots);

            cachedRoots = builtRoots;
            _cache?.Set(menuCacheKey, cachedRoots, TimeSpan.FromMinutes(10));
        }

        // Clone per-request so pruning never mutates the cached tree
        var roots = CloneTree(cachedRoots);

        // -----------------------------------------------------------------
        // Permission-based Menu Filtering for Non-Admin Users
        // -----------------------------------------------------------------
        var httpContext = _httpContextAccessor.HttpContext;
        var user = httpContext?.User;
        var role = user?.FindFirst(ClaimTypes.Role)?.Value;
        var accessCode = user?.FindFirst("AccessCode")?.Value;

        bool isAdmin = string.Equals(role, "Super Admin", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(role, "SuperAdmin", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ||
                       (user?.IsInRole("Super Admin") ?? false) ||
                       (user?.IsInRole("SuperAdmin") ?? false) ||
                       (user?.IsInRole("Admin") ?? false) ||
                       string.Equals(user?.Identity?.Name, "admin", StringComparison.OrdinalIgnoreCase);

        if (!isAdmin)
        {
            if (string.IsNullOrWhiteSpace(accessCode))
            {
                roots = new List<MenuDto>();
            }
            else
            {
                var cleanCode = accessCode.Trim();
                var accessCacheKey = $"MenuAccess_{cleanCode}";
                (HashSet<string> MenuIds, HashSet<string> Controllers) allowedSet;

                if (_cache != null && _cache.TryGetValue(accessCacheKey, out (HashSet<string> MenuIds, HashSet<string> Controllers) cachedAccess))
                {
                    allowedSet = cachedAccess;
                }
                else
                {
                    var allowedCodes = await _accessCodeRepository.All()
                        .AsNoTracking()
                        .Where(x => x.AccessCodeId == cleanCode && x.TitleCheck)
                        .Select(x => new { x.MenuId, x.ControllerName })
                        .ToListAsync();

                    var allowedMenuIds = new HashSet<string>(allowedCodes.Where(x => !string.IsNullOrEmpty(x.MenuId)).Select(x => x.MenuId!.Trim()), StringComparer.OrdinalIgnoreCase);
                    var allowedControllers = new HashSet<string>(allowedCodes.Where(x => !string.IsNullOrEmpty(x.ControllerName)).Select(x => x.ControllerName!.Trim()), StringComparer.OrdinalIgnoreCase);
                    allowedSet = (allowedMenuIds, allowedControllers);
                    _cache?.Set(accessCacheKey, allowedSet, TimeSpan.FromMinutes(5));
                }

                roots = PruneUnauthorizedMenus(roots, allowedSet.MenuIds, allowedSet.Controllers);
            }
        }

        return roots;
    }

    private static List<MenuDto> CloneTree(List<MenuDto> items)
    {
        return items.Select(item => new MenuDto
        {
            AutoId = item.AutoId,
            MenuId = item.MenuId,
            Title = item.Title,
            ParentId = item.ParentId,
            OrderBy = item.OrderBy,
            ControllerName = item.ControllerName,
            ViewName = item.ViewName,
            Icon = item.Icon,
            IsActive = item.IsActive,
            TableName = item.TableName,
            Children = item.Children != null ? CloneTree(item.Children) : new List<MenuDto>()
        }).ToList();
    }

    private static List<MenuDto> PruneUnauthorizedMenus(List<MenuDto> items, HashSet<string> allowedMenuIds, HashSet<string> allowedControllers)
    {
        var result = new List<MenuDto>();
        foreach (var item in items)
        {
            bool hasChildren = item.Children != null && item.Children.Any();
            if (hasChildren)
            {
                item.Children = PruneUnauthorizedMenus(item.Children!, allowedMenuIds, allowedControllers);
                // Keep parent folder if it still has permitted children
                if (item.Children.Any())
                {
                    result.Add(item);
                }
            }
            else
            {
                // Leaf menu: check if MenuId or ControllerName is permitted
                bool isAllowed = (!string.IsNullOrEmpty(item.MenuId) && allowedMenuIds.Contains(item.MenuId)) ||
                                 (!string.IsNullOrEmpty(item.ControllerName) && allowedControllers.Contains(item.ControllerName));
                if (isAllowed)
                {
                    result.Add(item);
                }
            }
        }
        return result;
    }
}
