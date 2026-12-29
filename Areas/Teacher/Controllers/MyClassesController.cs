using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class MyClassesController : Controller
{
    private readonly DbConnectionFactory _db;
    public MyClassesController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var page = await TeacherModuleCatalog.GetAsync(_db, "MyClasses");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "MyClasses";
        return View(page);
    }
}
