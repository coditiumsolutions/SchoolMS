using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class MyStudentsController : Controller
{
    private readonly DbConnectionFactory _db;
    public MyStudentsController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var page = await TeacherModuleCatalog.GetAsync(_db, "MyStudents");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "MyStudents";
        return View(page);
    }
}
