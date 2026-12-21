using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class AcademicSessionsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("AcademicSessions");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "AcademicSessions";
        return View(page);
    }
}
