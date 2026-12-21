using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Dashboard Overview";
        ViewData["ActiveMenu"] = "Dashboard";
        return View(DashboardFactory.Admin());
    }
}
