using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class ClassTimetableController : Controller
{
    private readonly DbConnectionFactory _db;
    public ClassTimetableController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Class Timetable";
        ViewData["ActiveMenu"] = "ClassTimetable";
        return View(await EmsPortalData.TimetableAsync(_db, "Class Timetable", "Weekly teaching schedule from EMS."));
    }
}
