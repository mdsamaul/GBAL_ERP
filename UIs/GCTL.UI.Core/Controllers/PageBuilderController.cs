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
        if (!User.IsInRole("Super Admin") && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
            return Forbid();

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

    [HttpGet]
    public async Task<IActionResult> GetTableDesign(string tableName)
    {
        if (!User.IsInRole("Super Admin") && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
            return Forbid();

        var saved = await _builderService.GetSavedDesignAsync(tableName, _environment.ContentRootPath);
        if (saved != null)
        {
            return Json(new { hasSavedDesign = true, design = saved });
        }

        var (primaryKey, fields) = await _builderService.GetTableSchemaAsync(tableName);
        var sps = await _builderService.GetStoredProceduresAsync();
        var clean = tableName.Contains('_') ? tableName[(tableName.LastIndexOf('_') + 1)..] : tableName;
        var detectedSp = sps.FirstOrDefault(s =>
            s.ProcedureName.Contains(clean, StringComparison.OrdinalIgnoreCase) &&
            s.ProcedureName.Contains("Get", StringComparison.OrdinalIgnoreCase))?.FullName;

        return Json(new
        {
            hasSavedDesign = false,
            primaryKey,
            fields,
            detectedSp
        });
    }

    [HttpPost]
    public async Task<IActionResult> SaveDesign([FromBody] PageDefinitionDto definition)
    {
        if (!User.IsInRole("Super Admin") && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
            return Forbid();

        await _builderService.SaveDesignAsync(definition, _environment.ContentRootPath);
        return Json(new { success = true, message = $"Design saved for {definition.TableName}." });
    }

    [HttpGet]
    public async Task<IActionResult> GetStoredProcedureDefinition(string spName)
    {
        if (!User.IsInRole("Super Admin") && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
            return Forbid();

        var def = await _builderService.GetStoredProcedureDefinitionAsync(spName);
        return Json(new { definition = def });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStoredProcedure([FromBody] SpUpdateRequestDto request)
    {
        if (!User.IsInRole("Super Admin") && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
            return Forbid();

        var (success, message) = await _builderService.SaveOrUpdateStoredProcedureAsync(request.SqlDefinition);
        return Json(new { success, message });
    }

    [HttpPost]
    public async Task<IActionResult> CreateSpAndIndexes([FromBody] PageDefinitionDto definition)
    {
        if (!User.IsInRole("Super Admin") && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
            return Forbid();

        var (success, message, spName, spSql, indexSql) = await _builderService.CreateSpAndIndexesAsync(definition, _environment.IsDevelopment());
        return Json(new { success, message, spName, spSql, indexSql });
    }

    [HttpPost]
    public async Task<IActionResult> AlterTable([FromBody] PageDefinitionDto definition)
    {
        if (!User.IsInRole("Super Admin") && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
            return Forbid();

        var (success, message, alterSql) = await _builderService.AlterTableAsync(definition, _environment.IsDevelopment());
        return Json(new { success, message, alterSql });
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
