using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class AnnouncementsController : Controller
{
    private readonly DbConnectionFactory _db;
    public AnnouncementsController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var page = await TeacherModuleCatalog.GetAsync(_db, "Announcements");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Announcements";
        return View(page);
    }
}
