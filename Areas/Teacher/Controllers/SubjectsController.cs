using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class SubjectsController : Controller
{
    public IActionResult Index()
    {
        var page = TeacherModuleCatalog.Get("Subjects");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Subjects";
        return View(page);
    }
}
