using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class StudentResultsController : Controller
{
    public IActionResult Index()
    {
        var page = TeacherModuleCatalog.Get("StudentResults");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "StudentResults";
        return View(page);
    }
}
