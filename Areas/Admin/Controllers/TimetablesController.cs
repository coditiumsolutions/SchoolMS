using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class TimetablesController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Timetables");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Timetables";
        return View(page);
    }
}
