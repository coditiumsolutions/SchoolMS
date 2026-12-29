using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class MyResultsController : Controller
{
    private readonly DbConnectionFactory _db;
    public MyResultsController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var page = await StudentModuleCatalog.GetAsync(_db, "MyResults");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "MyResults";
        return View(page);
    }
}
