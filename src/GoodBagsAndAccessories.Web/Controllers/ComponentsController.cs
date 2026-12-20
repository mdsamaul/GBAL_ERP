using GoodBagsAndAccessories.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoodBagsAndAccessories.Web.Controllers;

[Authorize]
public sealed class ComponentsController : Controller
{
    [HttpGet]
    public IActionResult Index() => View(BuildGrid());

    [HttpGet]
    public IActionResult GridData()
    {
        return Json(new[]
        {
            new { id = 1, name = "Example record one", status = "Ready" },
            new { id = 2, name = "Example record two", status = "In progress" },
            new { id = 3, name = "Example record three", status = "Complete" }
        });
    }

    private GridModel BuildGrid() => new()
    {
        GridId = "sharedComponentsGrid",
        ServerSide = false,
        AjaxUrl = Url.Action(nameof(GridData)),
        ShowRowNumbers = true,
        DefaultSortColumn = "name",
        DefaultSortDirection = "asc",
        CardWrapper = true,
        CardTitle = "Reusable custom grid",
        Columns =
        [
            new GridColumn { Data = "id", Header = "ID", Width = "10%", Align = "right" },
            new GridColumn { Data = "name", Header = "Name", Align = "left" },
            new GridColumn { Data = "status", Header = "Status", Align = "left" }
        ]
    };
}
