using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class TimetablePeriodsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("TimetablePeriods");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "TimetablePeriods";
        return View(page);
    }
}
