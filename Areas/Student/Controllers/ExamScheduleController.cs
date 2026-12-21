using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class ExamScheduleController : Controller
{
    public IActionResult Index()
    {
        var page = StudentModuleCatalog.Get("ExamSchedule");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "ExamSchedule";
        return View(page);
    }
}
