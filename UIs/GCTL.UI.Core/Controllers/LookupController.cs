using GCTL.Data.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GCTL.UI.Core.Controllers;

[Authorize]
[Route("[controller]/[action]")]
public sealed class LookupController : Controller
{
    private readonly GctlHrmContext _context;

    public LookupController(GctlHrmContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Employees(string? term = null, int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _context.HrmEmployees.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            query = query.Where(e =>
                e.EmployeeId.Contains(t) ||
                (e.FirstName != null && e.FirstName.Contains(t)) ||
                (e.LastName != null && e.LastName.Contains(t)));
        }

        var rows = await query
            .OrderBy(e => e.EmployeeId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize + 1)
            .Select(e => new { e.EmployeeId, e.FirstName, e.LastName })
            .ToListAsync();

        var items = rows.Select(e =>
        {
            var fullName = $"{e.FirstName} {e.LastName}".Trim();
            return new
            {
                id = e.EmployeeId,
                text = fullName.Length > 0 ? $"{fullName} ({e.EmployeeId})" : e.EmployeeId
            };
        }).ToList();

        return Ok(BuildPagedResponse(items, pageSize));
    }

    [HttpGet]
    public async Task<IActionResult> Customers(string? term = null, int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _context.SalesCustomers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            query = query.Where(c =>
                c.CustomerId.Contains(t) ||
                (c.CustomerName != null && c.CustomerName.Contains(t)));
        }

        var items = await query
            .OrderBy(c => c.CustomerName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize + 1)
            .Select(c => new
            {
                id = c.CustomerId,
                text = string.IsNullOrWhiteSpace(c.CustomerName)
                    ? c.CustomerId
                    : $"{c.CustomerName} ({c.CustomerId})"
            })
            .ToListAsync();

        return Ok(BuildPagedResponse(items, pageSize));
    }

    [HttpGet]
    public async Task<IActionResult> Users(string? term = null, int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _context.CoreUserInfos.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            query = query.Where(u =>
                (u.Username != null && u.Username.Contains(t)) ||
                (u.EmployeeId != null && u.EmployeeId.Contains(t)));
        }

        var items = await query
            .OrderBy(u => u.Username)
            .Skip((page - 1) * pageSize)
            .Take(pageSize + 1)
            .Select(u => new
            {
                id = u.EmployeeId ?? u.Username,
                text = string.IsNullOrWhiteSpace(u.EmployeeId)
                    ? u.Username
                    : $"{u.Username} ({u.EmployeeId})"
            })
            .ToListAsync();

        return Ok(BuildPagedResponse(items, pageSize));
    }

    [HttpGet]
    public async Task<IActionResult> Companies(string? term = null, int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _context.CoreCompanies.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            query = query.Where(c =>
                c.CompanyCode.Contains(t) ||
                (c.CompanyName != null && c.CompanyName.Contains(t)));
        }

        var items = await query
            .OrderBy(c => c.CompanyName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize + 1)
            .Select(c => new
            {
                id = c.CompanyCode,
                text = c.CompanyName ?? c.CompanyCode
            })
            .ToListAsync();

        return Ok(BuildPagedResponse(items, pageSize));
    }

    [HttpGet]
    public async Task<IActionResult> Branches(string? term = null, string? parentId = null, int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _context.CoreBranches.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(parentId))
        {
            query = query.Where(b => b.CompanyCode == parentId);
        }
        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            query = query.Where(b =>
                b.BranchCode.Contains(t) ||
                (b.BranchName != null && b.BranchName.Contains(t)));
        }

        var items = await query
            .OrderBy(b => b.BranchName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize + 1)
            .Select(b => new
            {
                id = b.BranchCode,
                text = b.BranchName ?? b.BranchCode
            })
            .ToListAsync();

        return Ok(BuildPagedResponse(items, pageSize));
    }

    [HttpGet]
    public async Task<IActionResult> Departments(string? term = null, int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _context.HrmDefDepartments.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            query = query.Where(d =>
                d.DepartmentCode.Contains(t) ||
                (d.DepartmentName != null && d.DepartmentName.Contains(t)));
        }

        var items = await query
            .OrderBy(d => d.DepartmentName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize + 1)
            .Select(d => new
            {
                id = d.DepartmentCode,
                text = d.DepartmentName ?? d.DepartmentCode
            })
            .ToListAsync();

        return Ok(BuildPagedResponse(items, pageSize));
    }

    [HttpGet]
    public async Task<IActionResult> Designations(string? term = null, int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _context.HrmDefDesignations.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            query = query.Where(d =>
                d.DesignationCode.Contains(t) ||
                (d.DesignationName != null && d.DesignationName.Contains(t)));
        }

        var items = await query
            .OrderBy(d => d.DesignationName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize + 1)
            .Select(d => new
            {
                id = d.DesignationCode,
                text = d.DesignationName ?? d.DesignationCode
            })
            .ToListAsync();

        return Ok(BuildPagedResponse(items, pageSize));
    }

    private static object BuildPagedResponse<T>(List<T> items, int pageSize)
    {
        var hasMore = items.Count > pageSize;
        var results = hasMore ? items.Take(pageSize).ToList() : items;
        return new
        {
            results,
            pagination = new { more = hasMore }
        };
    }
}
