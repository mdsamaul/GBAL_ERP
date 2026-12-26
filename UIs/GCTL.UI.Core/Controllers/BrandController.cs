using GCTL.Core.ViewModels.Brand;
using GCTL.Service.Brand;
using GCTL.UI.Core.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GCTL.UI.Core.Controllers;

[Authorize]
public class BrandController : BaseController
{
    private readonly IBrandService _service;

    public BrandController(IBrandService service)
    {
        _service = service;
    }

    [ModulePermission(PermissionType.Page)]
    public IActionResult Index()
    {
        ViewData["Title"] = "Brand Setup";
        return View(new BrandSetupViewModel());
    }

    [HttpGet]
    public async Task<IActionResult> GetPaginatedData(int draw = 1, int start = 0, int length = 10)
    {
        var page = (start / Math.Max(1, length)) + 1;
        var search = Request.Query["search[value]"].FirstOrDefault();
        var (data, total) = await _service.GetPaginatedAsync(search, page, length, null, "DESC");
        return Json(new { draw, recordsTotal = total, recordsFiltered = total, data });
    }

    [HttpGet]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _service.GetByIdAsync(id);
        return Json(item);
    }

    [HttpPost]
    [ModulePermission(PermissionType.Add)]
    public async Task<IActionResult> Save(BrandSetupViewModel model)
    {
        var (success, message) = await _service.SaveAsync(model);
        return Json(new { isSuccess = success, message });
    }

    [HttpPost]
    [ModulePermission(PermissionType.Delete)]
    public async Task<IActionResult> Delete([FromBody] List<string> ids)
    {
        var (success, message) = await _service.DeleteAsync(ids, LoginInfo?.Username, LoginInfo?.IPAddress, LoginInfo?.MacAddress);
        return Json(new { isSuccess = success, message });
    }
}
