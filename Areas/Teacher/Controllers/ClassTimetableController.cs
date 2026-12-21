using Microsoft.AspNetCore.Mvc;
using SchoolMS.Models;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class ClassTimetableController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Class Timetable";
        ViewData["ActiveMenu"] = "ClassTimetable";
        return View(new TimetableGridViewModel
        {
            Title = "Class Timetable",
            Subtitle = "Weekly teaching schedule for your assigned classes.",
            Days = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"],
            Rows =
            [
                new TimetableGridRow { Period = "Period 1", Time = "08:00 - 08:45", Cells = ["8-A English", "9-A English", "8-A English", "9-A English", "8-A English"] },
                new TimetableGridRow { Period = "Period 2", Time = "08:45 - 09:30", Cells = ["9-A English", "8-A English", "Free", "8-A English", "9-A English"] },
                new TimetableGridRow { Period = "Period 3", Time = "09:45 - 10:30", Cells = ["8-A Literature", "Free", "9-A English", "Free", "8-A Literature"] },
                new TimetableGridRow { Period = "Period 4", Time = "10:30 - 11:15", Cells = ["Free", "9-A Literature", "8-A English", "9-A Literature", "Free"] },
                new TimetableGridRow { Period = "Period 5", Time = "11:30 - 12:15", Cells = ["9-A English", "8-A Spoken", "Free", "8-A Spoken", "9-A English"] },
                new TimetableGridRow { Period = "Period 6", Time = "12:15 - 13:00", Cells = ["8-A Spoken", "Free", "9-A Spoken", "Free", "Staff Meeting"] }
            ]
        });
    }
}

