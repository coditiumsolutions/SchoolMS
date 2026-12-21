using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class StaffAttendanceController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("StaffAttendance");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "StaffAttendance";
        return View(page);
    }
}
