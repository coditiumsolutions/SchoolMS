using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class MyStudentsController : Controller
{
    public IActionResult Index()
    {
        var page = TeacherModuleCatalog.Get("MyStudents");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "MyStudents";
        return View(page);
    }
}
