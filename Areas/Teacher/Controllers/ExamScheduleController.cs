using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class ExamScheduleController : Controller
{
    private readonly DbConnectionFactory _db;
    public ExamScheduleController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var page = await TeacherModuleCatalog.GetAsync(_db, "ExamSchedule");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "ExamSchedule";
        return View(page);
    }
}
