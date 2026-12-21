using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class StudentAttendanceController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("StudentAttendance");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "StudentAttendance";
        return View(page);
    }
}
