using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class StudentGuardiansController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("StudentGuardians");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "StudentGuardians";
        return View(page);
    }
}
