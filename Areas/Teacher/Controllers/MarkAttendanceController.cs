using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;
using SchoolMS.Models;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class MarkAttendanceController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Mark Student Attendance";
        ViewData["ActiveMenu"] = "MarkAttendance";
        var students = SampleData.Students
            .Where(s => s.ClassName == "Grade 8" && s.Section == "A")
            .Select(s => new AttendanceStudentRow
            {
                RollNo = s.AdmissionNo,
                Name = s.Name,
                Status = s.Name == "Zain Ali" ? "Late" : "Present"
            }).ToList();

        return View(new AttendanceMarkViewModel
        {
            ClassName = "Grade 8",
            Section = "A",
            Date = SampleData.Today,
            Students = students
        });
    }
}
