using Microsoft.AspNetCore.Mvc;
using SchoolMS.Models;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class ProgressReportController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Progress Report";
        ViewData["ActiveMenu"] = "ProgressReport";
        return View(new ProgressReportViewModel
        {
            StudentName = "Ahmed Raza",
            ClassName = "Grade 8-A",
            Session = "2026-2027",
            RollNo = "STU-0801",
            OverallGrade = "A",
            Percentage = "86.4%",
            Remarks = "Ahmed is a consistent student with strong performance in Mathematics and English.",
            Subjects =
            [
                new ProgressSubjectRow { Subject = "English", Total = 100, Obtained = 86, Grade = "A" },
                new ProgressSubjectRow { Subject = "Mathematics", Total = 100, Obtained = 91, Grade = "A+" },
                new ProgressSubjectRow { Subject = "Science", Total = 100, Obtained = 84, Grade = "A" },
                new ProgressSubjectRow { Subject = "Urdu", Total = 100, Obtained = 81, Grade = "A" },
                new ProgressSubjectRow { Subject = "Computer Science", Total = 75, Obtained = 70, Grade = "A" },
                new ProgressSubjectRow { Subject = "Islamiat", Total = 100, Obtained = 88, Grade = "A" }
            ]
        });
    }
}
