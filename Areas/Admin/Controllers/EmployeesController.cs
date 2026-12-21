using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class EmployeesController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("Employees");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "Employees";
        return View(page);
    }
}
