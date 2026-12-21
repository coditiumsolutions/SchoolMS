using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class AnnouncementsController : Controller
{
    public IActionResult Index()
    {
        var page = StudentModuleCatalog.Get("Announcements");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Announcements";
        return View(page);
    }
}
