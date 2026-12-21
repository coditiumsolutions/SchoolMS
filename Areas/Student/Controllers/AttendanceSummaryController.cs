using Microsoft.AspNetCore.Mvc;
using SchoolMS.Models;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class AttendanceSummaryController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Attendance Summary";
        ViewData["ActiveMenu"] = "AttendanceSummary";
        return View(new AttendanceSummaryViewModel
        {
            Present = 148,
            Absent = 4,
            Late = 6,
            Leave = 3,
            Percentage = "93%",
            Months =
            [
                new AttendanceMonthRow { Month = "April 2026", WorkingDays = 22, Present = 21, Percentage = "95%" },
                new AttendanceMonthRow { Month = "May 2026", WorkingDays = 21, Present = 20, Percentage = "95%" },
                new AttendanceMonthRow { Month = "June 2026", WorkingDays = 18, Present = 17, Percentage = "94%" },
                new AttendanceMonthRow { Month = "September 2026", WorkingDays = 22, Present = 20, Percentage = "91%" },
                new AttendanceMonthRow { Month = "October 2026", WorkingDays = 23, Present = 22, Percentage = "96%" },
                new AttendanceMonthRow { Month = "November 2026", WorkingDays = 21, Present = 19, Percentage = "90%" },
                new AttendanceMonthRow { Month = "December 2026", WorkingDays = 16, Present = 15, Percentage = "94%" }
            ]
        });
    }
}
