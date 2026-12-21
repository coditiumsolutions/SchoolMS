using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class OutstandingFeesController : Controller
{
    public IActionResult Index()
    {
        var page = StudentModuleCatalog.Get("OutstandingFees");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "OutstandingFees";
        return View(page);
    }
}
