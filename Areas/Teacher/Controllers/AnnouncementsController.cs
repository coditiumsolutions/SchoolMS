using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class AnnouncementsController : Controller
{
    public IActionResult Index()
    {
        var page = TeacherModuleCatalog.Get("Announcements");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Announcements";
        return View(page);
    }
}
