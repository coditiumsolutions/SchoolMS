using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class RolesController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Roles");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Roles";
        return View(page);
    }
}
