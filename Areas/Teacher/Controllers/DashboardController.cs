using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class DashboardController : Controller
{
    private readonly DbConnectionFactory _db;
    public DashboardController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Dashboard Overview";
        ViewData["ActiveMenu"] = "Dashboard";
        try
        {
            return View(await DashboardFactory.TeacherAsync(_db));
        }
        catch (Exception ex)
        {
            ViewData["Error"] = "Unable to load dashboard data from EMS. " + ex.Message;
            return View(DashboardFactory.Teacher());
        }
    }
}
