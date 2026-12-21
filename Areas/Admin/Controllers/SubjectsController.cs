using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class SubjectsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Subjects");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Subjects";
        return View(page);
    }
}
