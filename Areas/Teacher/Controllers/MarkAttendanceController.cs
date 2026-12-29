using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class MarkAttendanceController : Controller
{
    private readonly DbConnectionFactory _db;
    public MarkAttendanceController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Mark Student Attendance";
        ViewData["ActiveMenu"] = "MarkAttendance";
        return View(await EmsPortalData.MarkAttendanceAsync(_db));
    }
}
