using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class NotificationsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Notifications");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Notifications";
        return View(page);
    }
}
