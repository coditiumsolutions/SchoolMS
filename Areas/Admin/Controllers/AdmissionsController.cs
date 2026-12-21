using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class AdmissionsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Admissions");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Admissions";
        return View(page);
    }
}
