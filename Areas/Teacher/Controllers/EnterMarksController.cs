using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class EnterMarksController : Controller
{
    private readonly DbConnectionFactory _db;
    public EnterMarksController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Enter Student Marks";
        ViewData["ActiveMenu"] = "EnterMarks";
        return View(await EmsPortalData.EnterMarksAsync(_db));
    }
}
