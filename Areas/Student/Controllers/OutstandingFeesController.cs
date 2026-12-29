using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class OutstandingFeesController : Controller
{
    private readonly DbConnectionFactory _db;
    public OutstandingFeesController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var page = await StudentModuleCatalog.GetAsync(_db, "OutstandingFees");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "OutstandingFees";
        return View(page);
    }
}
