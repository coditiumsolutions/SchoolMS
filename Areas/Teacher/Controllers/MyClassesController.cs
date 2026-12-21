using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class MyClassesController : Controller
{
    public IActionResult Index()
    {
        var page = TeacherModuleCatalog.Get("MyClasses");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "MyClasses";
        return View(page);
    }
}
