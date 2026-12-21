using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class UserRolesController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("UserRoles");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "UserRoles";
        return View(page);
    }
}
