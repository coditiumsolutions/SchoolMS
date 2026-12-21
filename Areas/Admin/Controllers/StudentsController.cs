using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class StudentsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Students");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Students";
        return View(page);
    }
}
