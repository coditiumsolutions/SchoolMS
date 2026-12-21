using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class BookIssuesController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("BookIssues");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "BookIssues";
        return View(page);
    }
}
