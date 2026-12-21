using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class SchoolsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Schools");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Schools";
        return View(page);
    }
}
