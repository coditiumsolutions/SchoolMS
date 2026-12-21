using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class NotificationsController : Controller
{
    public IActionResult Index()
    {
        var page = StudentModuleCatalog.Get("Notifications");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Notifications";
        return View(page);
    }
}
