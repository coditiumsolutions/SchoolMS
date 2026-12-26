using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    private readonly DbConnectionFactory _db;

    public DashboardController(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Dashboard Overview";
        ViewData["ActiveMenu"] = "Dashboard";
        try
        {
            return View(await DashboardFactory.AdminAsync(_db));
        }
        catch (Exception ex)
        {
            ViewData["Error"] = "Unable to load dashboard data from SchoolMS2. " + ex.Message;
            return View(DashboardFactory.Admin());
        }
    }
}
