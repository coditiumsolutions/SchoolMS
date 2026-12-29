using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class MyTimetableController : Controller
{
    private readonly DbConnectionFactory _db;
    public MyTimetableController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "My Timetable";
        ViewData["ActiveMenu"] = "MyTimetable";
        return View(await EmsPortalData.TimetableAsync(_db, "My Timetable", "Weekly class schedule from EMS."));
    }
}
