using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class DesignationsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Designations");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Designations";
        return View(page);
    }
}
