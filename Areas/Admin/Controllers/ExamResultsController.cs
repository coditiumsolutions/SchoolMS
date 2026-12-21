using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class ExamResultsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("ExamResults");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "ExamResults";
        return View(page);
    }
}
