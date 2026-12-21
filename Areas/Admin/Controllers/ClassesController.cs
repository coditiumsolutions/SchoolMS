using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class ClassesController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Classes");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Classes";
        return View(page);
    }
}
