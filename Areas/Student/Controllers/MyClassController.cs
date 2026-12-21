using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class MyClassController : Controller
{
    public IActionResult Index()
    {
        var page = StudentModuleCatalog.Get("MyClass");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "MyClass";
        return View(page);
    }
}
