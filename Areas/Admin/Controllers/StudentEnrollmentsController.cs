using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class StudentEnrollmentsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("StudentEnrollments");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "StudentEnrollments";
        return View(page);
    }
}
