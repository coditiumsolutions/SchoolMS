using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class AttendanceSummaryController : Controller
{
    private readonly DbConnectionFactory _db;
    public AttendanceSummaryController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Attendance Summary";
        ViewData["ActiveMenu"] = "AttendanceSummary";
        return View(await EmsPortalData.AttendanceSummaryAsync(_db));
    }
}
