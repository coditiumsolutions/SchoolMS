using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class NotificationsController : Controller
{
    public IActionResult Index()
    {
        var page = TeacherModuleCatalog.Get("Notifications");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Notifications";
        return View(page);
    }
}
