using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class TransportController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Transport");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Transport";
        return View(page);
    }
}
