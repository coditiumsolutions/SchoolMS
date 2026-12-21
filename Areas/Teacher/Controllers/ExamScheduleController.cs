using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class ExamScheduleController : Controller
{
    public IActionResult Index()
    {
        var page = TeacherModuleCatalog.Get("ExamSchedule");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "ExamSchedule";
        return View(page);
    }
}
