using GCTL.Core.Data;
using GCTL.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GCTL.UI.Core.Controllers;

[Authorize]
public class DeleteHistoryController : BaseController
{
    private readonly IRepository<DeleteHistory> _deleteHistoryRepository;

    public DeleteHistoryController(IRepository<DeleteHistory> deleteHistoryRepository)
    {
        _deleteHistoryRepository = deleteHistoryRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 50, string? search = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 10, 200);

        var query = _deleteHistoryRepository.All().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                (x.TableName != null && x.TableName.Contains(term)) ||
                (x.Luser != null && x.Luser.Contains(term)) ||
                (x.Field1 != null && x.Field1.Contains(term)) ||
                (x.Field2 != null && x.Field2.Contains(term)));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.Ldate)
            .ThenByDescending(x => x.AutoId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.Total = total;
        ViewBag.Search = search;
        return View(items);
    }
}
