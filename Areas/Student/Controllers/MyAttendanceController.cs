using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class MyAttendanceController : Controller
{
    public IActionResult Index()
    {
        var page = StudentModuleCatalog.Get("MyAttendance");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "MyAttendance";
        return View(page);
    }
}
