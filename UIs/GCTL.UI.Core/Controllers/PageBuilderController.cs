using GCTL.Core.ViewModels.PageBuilder;
using GCTL.Service.PageBuilder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GCTL.UI.Core.Controllers;

[Authorize]
public class PageBuilderController : BaseController
{
    private readonly IPageBuilderService _builderService;
    private readonly IWebHostEnvironment _environment;

    public PageBuilderController(
        IPageBuilderService builderService,
        IWebHostEnvironment environment)
    {
        _builderService = builderService;
        _environment = environment;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!User.IsInRole("Super Admin") && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
        {
            return RedirectToAction("AccessDenied", "Account");
        }

        ViewData["Title"] = "Page Builder";
        var tableInfos = await _builderService.GetDatabaseTablesWithScreenStatusAsync(_environment.ContentRootPath);
        ViewBag.TableInfos = tableInfos;
        ViewBag.Tables = tableInfos.Select(t => t.TableName).ToList();
        ViewBag.StoredProcedures = await _builderService.GetStoredProceduresAsync();
        var parents = await _builderService.GetParentMenusAsync();
        ViewBag.ParentMenus = new SelectList(
            parents.Select(p => new { Id = p.MenuId, Name = p.Title }).Prepend(new { Id = "0", Name = "-- Root Menu --" }),
            "Id", "Name");
        ViewBag.IsDevelopment = _environment.IsDevelopment();

        return View(new PageDefinitionDto
        {
            Fields =
            [
                new PageFieldDto { ColumnName = "Name", Label = "Name", SqlType = "nvarchar(150)", InputType = "Text", IsRequired = true, ShowInGrid = true, IsSearchable = true, IsSortable = true }
            ]
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetTableColumns(string tableName)
    {
        var cols = await _builderService.GetTableColumnsAsync(tableName);
        return Json(cols);
    }

    [HttpGet]
    public async Task<IActionResult> GetTableSchema(string tableName)
    {
        if (!User.IsInRole("Super Admin") && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
            return Forbid();

        var (primaryKey, fields) = await _builderService.GetTableSchemaAsync(tableName);
        return Json(new { primaryKey, fields });
    }

    [HttpGet]
    public async Task<IActionResult> GetStoredProcedures()
    {
        if (!User.IsInRole("Super Admin") && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
            return Forbid();

        var list = await _builderService.GetStoredProceduresAsync();
        return Json(list);
    }

    [HttpGet]
    public async Task<IActionResult> GetStoredProcedureParameters(string spName)
    {
        if (!User.IsInRole("Super Admin") && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
            return Forbid();

        var list = await _builderService.GetStoredProcedureParametersAsync(spName);
        return Json(list);
    }

    [HttpPost]
    public async Task<IActionResult> ExecuteStoredProcedure([FromBody] SpExecuteRequestDto request)
    {
        if (!User.IsInRole("Super Admin") && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
            return Forbid();

        var result = await _builderService.ExecuteStoredProcedureAsync(request);
        return Json(result);
    }

    [HttpPost]
    public async Task<IActionResult> Generate([FromBody] PageDefinitionDto definition)
    {
        if (!User.IsInRole("Super Admin") && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var result = await _builderService.GenerateAsync(
            definition,
            _environment.ContentRootPath,
            _environment.IsDevelopment());

        return Json(result);
    }
}
