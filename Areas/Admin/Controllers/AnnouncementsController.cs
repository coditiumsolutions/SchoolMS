using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class AnnouncementsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Announcements");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Announcements";
        return View(page);
    }
}
