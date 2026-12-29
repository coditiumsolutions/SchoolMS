using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class ProgressReportController : Controller
{
    private readonly DbConnectionFactory _db;
    public ProgressReportController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Progress Report";
        ViewData["ActiveMenu"] = "ProgressReport";
        return View(await EmsPortalData.ProgressReportAsync(_db));
    }
}
