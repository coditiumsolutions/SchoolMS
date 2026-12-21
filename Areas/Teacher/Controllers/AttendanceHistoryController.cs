using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class AttendanceHistoryController : Controller
{
    public IActionResult Index()
    {
        var page = TeacherModuleCatalog.Get("AttendanceHistory");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "AttendanceHistory";
        return View(page);
    }
}
