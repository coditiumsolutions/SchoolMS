using System.Text.Json;
using SchoolMS.Models;

namespace SchoolMS.Data;

public static class DashboardFactory
{
    public static AdminDashboardViewModel Admin()
    {
        return new AdminDashboardViewModel
        {
            Stats =
            [
                new StatCard { Label = "Total Students", Value = "411", Hint = "Across all campuses", Icon = "bi-mortarboard", Tone = "navy" },
                new StatCard { Label = "Total Teachers", Value = "18", Hint = "Active teaching staff", Icon = "bi-person-workspace", Tone = "blue" },
                new StatCard { Label = "Total Employees", Value = "42", Hint = "Including support staff", Icon = "bi-people", Tone = "teal" },
                new StatCard { Label = "Total Classes", Value = "16", Hint = "Current academic session", Icon = "bi-building", Tone = "gold" },
                new StatCard { Label = "Total Fee Collection", Value = "PKR 11.85M", Hint = "Collected this year", Icon = "bi-cash-stack", Tone = "green" },
                new StatCard { Label = "Pending Fees", Value = "PKR 1.42M", Hint = "Outstanding vouchers", Icon = "bi-exclamation-circle", Tone = "orange" },
                new StatCard { Label = "Today's Student Attendance", Value = "94%", Hint = "386 present of 411", Icon = "bi-calendar-check", Tone = "blue" },
                new StatCard { Label = "Today's Staff Attendance", Value = "96%", Hint = "40 present of 42", Icon = "bi-person-check", Tone = "navy" }
            ],
            RecentAdmissions = new DashboardTable
            {
                Title = "Recent Admissions",
                LinkText = "View all",
                LinkUrl = "/Admin/Admissions",
                Columns = ["Application No", "Applicant", "Class", "Campus", "Status"],
                Rows = SampleData.Admissions.Take(6).Select(a => new List<string> { a.ApplicationNo, a.Applicant, a.ClassName, a.Campus, a.Status }).ToList()
            },
            RecentPayments = new DashboardTable
            {
                Title = "Recent Fee Payments",
                LinkText = "View all",
                LinkUrl = "/Admin/FeePayments",
                Columns = ["Receipt", "Student", "Amount", "Date", "Method"],
                Rows = SampleData.FeePayments.Take(6).Select(p => new List<string> { p.ReceiptNo, p.Student, "PKR " + p.Amount, p.PaidOn, p.Method }).ToList()
            },
            FeeChartJson = JsonSerializer.Serialize(new { labels = SampleData.MonthLabels, values = SampleData.MonthlyFeeCollection }),
            AttendanceChartJson = JsonSerializer.Serialize(new { labels = SampleData.WeekDays, present = SampleData.AttendancePresent, absent = SampleData.AttendanceAbsent, late = SampleData.AttendanceLate }),
            EnrollmentChartJson = JsonSerializer.Serialize(new { labels = SampleData.EnrollmentLabels, values = SampleData.EnrollmentByClass })
        };
    }

    public static TeacherDashboardViewModel Teacher()
    {
        return new TeacherDashboardViewModel
        {
            Stats =
            [
                new StatCard { Label = "Assigned Classes", Value = "2", Hint = "Grade 8-A and Grade 9-A", Icon = "bi-easel", Tone = "navy" },
                new StatCard { Label = "Total Students", Value = "57", Hint = "Across assigned classes", Icon = "bi-people", Tone = "blue" },
                new StatCard { Label = "Today's Classes", Value = "5", Hint = "Monday schedule", Icon = "bi-clock-history", Tone = "teal" },
                new StatCard { Label = "Attendance Marked Today", Value = "1 / 2", Hint = "Grade 8-A completed", Icon = "bi-clipboard-check", Tone = "green" },
                new StatCard { Label = "Upcoming Examinations", Value = "2", Hint = "Mid term in January", Icon = "bi-journal-text", Tone = "gold" }
            ],
            TodaySchedule = new DashboardTable
            {
                Title = "Today's Class Schedule",
                LinkText = "Full timetable",
                LinkUrl = "/Teacher/ClassTimetable",
                Columns = ["Period", "Time", "Class", "Subject", "Room"],
                Rows =
                [
                    ["Period 1", "08:00 - 08:45", "Grade 8-A", "English", "R-12"],
                    ["Period 2", "08:45 - 09:30", "Grade 9-A", "English", "R-14"],
                    ["Period 3", "09:45 - 10:30", "Grade 8-A", "English Literature", "R-12"],
                    ["Period 5", "11:30 - 12:15", "Grade 9-A", "English", "R-14"],
                    ["Period 6", "12:15 - 13:00", "Grade 8-A", "Spoken English", "Lab-2"]
                ]
            },
            RecentAttendance = new DashboardTable
            {
                Title = "My Recent Attendance",
                LinkText = "History",
                LinkUrl = "/Teacher/AttendanceHistory",
                Columns = ["Date", "Class", "Present", "Absent", "Late"],
                Rows =
                [
                    ["21 Dec 2026", "Grade 8-A", "28", "1", "1"],
                    ["20 Dec 2026", "Grade 8-A", "29", "1", "0"],
                    ["20 Dec 2026", "Grade 9-A", "26", "1", "0"],
                    ["19 Dec 2026", "Grade 8-A", "30", "0", "0"]
                ]
            },
            UpcomingExams = new DashboardTable
            {
                Title = "Upcoming Exams",
                LinkText = "Exam schedule",
                LinkUrl = "/Teacher/ExamSchedule",
                Columns = ["Exam", "Class", "Subject", "Date"],
                Rows =
                [
                    ["Mid Term", "Grade 8", "English", "10 Jan 2027"],
                    ["Mid Term", "Grade 9", "English", "11 Jan 2027"]
                ]
            },
            Announcements = new DashboardTable
            {
                Title = "Recent Announcements",
                LinkText = "View all",
                LinkUrl = "/Teacher/Announcements",
                Columns = ["Title", "Audience", "Date"],
                Rows = SampleData.Announcements.Take(4).Select(a => new List<string> { a.Title, a.Audience, a.PublishedOn }).ToList()
            }
        };
    }

    public static StudentDashboardViewModel Student()
    {
        return new StudentDashboardViewModel
        {
            Stats =
            [
                new StatCard { Label = "Current Class", Value = "Grade 8-A", Hint = "Main Campus", Icon = "bi-easel", Tone = "navy" },
                new StatCard { Label = "Attendance Percentage", Value = "93%", Hint = "This academic session", Icon = "bi-calendar2-check", Tone = "green" },
                new StatCard { Label = "Total Fee", Value = "PKR 46,500", Hint = "Oct - Dec 2026", Icon = "bi-wallet2", Tone = "blue" },
                new StatCard { Label = "Paid Fee", Value = "PKR 46,500", Hint = "All current dues cleared", Icon = "bi-check2-circle", Tone = "teal" },
                new StatCard { Label = "Outstanding Fee", Value = "PKR 0", Hint = "No pending voucher", Icon = "bi-cash-coin", Tone = "gold" },
                new StatCard { Label = "Upcoming Exams", Value = "5", Hint = "Mid term from 10 Jan", Icon = "bi-journal-bookmark", Tone = "orange" }
            ],
            WeeklyTimetable = new DashboardTable
            {
                Title = "Weekly Timetable",
                LinkText = "Full timetable",
                LinkUrl = "/Student/MyTimetable",
                Columns = ["Day", "Period 1", "Period 2", "Period 3", "Period 4"],
                Rows =
                [
                    ["Monday", "English", "Mathematics", "Science", "Urdu"],
                    ["Tuesday", "Mathematics", "English", "Islamiat", "Computer"],
                    ["Wednesday", "Science", "Urdu", "English", "Mathematics"],
                    ["Thursday", "English", "Computer", "Science", "Islamiat"],
                    ["Friday", "Mathematics", "Science", "Urdu", "English"]
                ]
            },
            RecentAttendance = new DashboardTable
            {
                Title = "Recent Attendance",
                LinkText = "My attendance",
                LinkUrl = "/Student/MyAttendance",
                Columns = ["Date", "Status", "Time In"],
                Rows = SampleData.StudentAttendance.Where(a => a.Student == "Ahmed Raza").Take(5)
                    .Select(a => new List<string> { a.Date, a.Status, a.TimeIn }).ToList()
            },
            LatestResults = new DashboardTable
            {
                Title = "Latest Examination Results",
                LinkText = "My results",
                LinkUrl = "/Student/MyResults",
                Columns = ["Subject", "Marks", "Grade", "Status"],
                Rows = SampleData.ExamResults.Where(r => r.Student == "Ahmed Raza")
                    .Select(r => new List<string> { r.Subject, $"{r.Obtained}/{r.MaxMarks}", r.Grade, r.Status }).ToList()
            },
            Announcements = new DashboardTable
            {
                Title = "Recent Announcements",
                LinkText = "View all",
                LinkUrl = "/Student/Announcements",
                Columns = ["Title", "Date"],
                Rows = SampleData.Announcements.Where(a => a.Audience is "All" or "Students").Take(4)
                    .Select(a => new List<string> { a.Title, a.PublishedOn }).ToList()
            },
            PaidPercent = 100,
            TotalFee = "PKR 46,500",
            PaidFee = "PKR 46,500",
            OutstandingFee = "PKR 0"
        };
    }
}
