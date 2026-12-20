using System.ComponentModel.DataAnnotations;
using GCTL.Core.Pagination;
using GCTL.Service.Identity;
using GCTL.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GCTL.Web.Controllers;

[Authorize(Policy = "Permission:User.View")]
public sealed class UsersController(IUserManagementService userManagementService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, PageRequest.MaximumPageSize)] int pageSize = PageRequest.DefaultPageSize,
        [FromQuery, StringLength(128)] string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var request = new PaginationRequest(
            pageNumber,
            pageSize,
            searchTerm,
            sortColumn: "createdAtUtc",
            sortOrder: "desc");
        var users = await userManagementService.GetUsersAsync(request, cancellationToken);

        return View(new UsersIndexViewModel(users, request.SearchTerm));
    }
}
