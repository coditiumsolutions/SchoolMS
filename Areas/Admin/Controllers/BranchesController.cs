using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class BranchesController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Branches");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Branches";
        return View(page);
    }
}
