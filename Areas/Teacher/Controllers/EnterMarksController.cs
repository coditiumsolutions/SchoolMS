using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;
using SchoolMS.Models;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class EnterMarksController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Enter Student Marks";
        ViewData["ActiveMenu"] = "EnterMarks";
        var marks = new[] { 86, 93, 72, 88 };
        var students = SampleData.Students
            .Where(s => s.ClassName == "Grade 8" && s.Section == "A")
            .Select((s, i) => new MarksStudentRow
            {
                RollNo = s.AdmissionNo,
                Name = s.Name,
                MaxMarks = 100,
                Obtained = marks[i % marks.Length]
            }).ToList();

        return View(new MarksEntryViewModel
        {
            Exam = "First Term Examination",
            ClassName = "Grade 8-A",
            Subject = "English",
            Students = students
        });
    }
}
