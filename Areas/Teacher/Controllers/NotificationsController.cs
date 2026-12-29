using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class NotificationsController : Controller
{
    private readonly DbConnectionFactory _db;
    public NotificationsController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var page = await TeacherModuleCatalog.GetAsync(_db, "Notifications");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Notifications";
        return View(page);
    }
}
