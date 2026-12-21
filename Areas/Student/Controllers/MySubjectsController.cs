using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class MySubjectsController : Controller
{
    public IActionResult Index()
    {
        var page = StudentModuleCatalog.Get("MySubjects");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "MySubjects";
        return View(page);
    }
}
