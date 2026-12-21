using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class DepartmentsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Departments");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Departments";
        return View(page);
    }
}
