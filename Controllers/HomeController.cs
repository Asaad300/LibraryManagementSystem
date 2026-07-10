using LibraryManagementSystem.Filters;
using LibraryManagementSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers;

/// <summary>Admin dashboard — restricted to Admin role.</summary>
[AdminOnly]
public class HomeController : Controller
{
    private readonly IDashboardRepository _dashboard;
    public HomeController(IDashboardRepository dashboard) => _dashboard = dashboard;

    public async Task<IActionResult> Index()
    {
        var vm = await _dashboard.GetDashboardDataAsync();
        return View(vm);
    }

    [HttpGet("/Admin")]
    public IActionResult AdminRedirect() => RedirectToAction(nameof(Index));

    [Route("Home/Error")]
    public IActionResult Error() => View();
}
