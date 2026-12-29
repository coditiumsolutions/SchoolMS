using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class MySubjectsController : Controller
{
    private readonly DbConnectionFactory _db;
    public MySubjectsController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var page = await StudentModuleCatalog.GetAsync(_db, "MySubjects");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "MySubjects";
        return View(page);
    }
}
