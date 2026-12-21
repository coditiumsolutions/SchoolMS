using Microsoft.AspNetCore.Mvc;
using SchoolMS.Models;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class MyTimetableController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "My Timetable";
        ViewData["ActiveMenu"] = "MyTimetable";
        return View(new TimetableGridViewModel
        {
            Title = "My Timetable",
            Subtitle = "Weekly class schedule for Grade 8-A.",
            Days = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"],
            Rows =
            [
                new TimetableGridRow { Period = "Period 1", Time = "08:00 - 08:45", Cells = ["English", "Mathematics", "Science", "English", "Mathematics"] },
                new TimetableGridRow { Period = "Period 2", Time = "08:45 - 09:30", Cells = ["Mathematics", "English", "Urdu", "Computer", "Science"] },
                new TimetableGridRow { Period = "Period 3", Time = "09:45 - 10:30", Cells = ["Science", "Islamiat", "English", "Science", "Urdu"] },
                new TimetableGridRow { Period = "Period 4", Time = "10:30 - 11:15", Cells = ["Urdu", "Computer", "Mathematics", "Islamiat", "English"] },
                new TimetableGridRow { Period = "Period 5", Time = "11:30 - 12:15", Cells = ["Computer", "Science", "Islamiat", "Urdu", "Computer"] },
                new TimetableGridRow { Period = "Period 6", Time = "12:15 - 13:00", Cells = ["Islamiat", "Urdu", "Computer", "Mathematics", "Library"] }
            ]
        });
    }
}

