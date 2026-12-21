using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class ExamsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Exams");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Exams";
        return View(page);
    }
}
