using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class MyResultsController : Controller
{
    public IActionResult Index()
    {
        var page = StudentModuleCatalog.Get("MyResults");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "MyResults";
        return View(page);
    }
}
