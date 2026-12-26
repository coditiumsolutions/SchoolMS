using System.Globalization;
using System.Text.Json;
using Microsoft.Data.SqlClient;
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

    public static async Task<AdminDashboardViewModel> AdminAsync(DbConnectionFactory db)
    {
        await using var connection = db.Create();
        await connection.OpenAsync();

        async Task<int> ScalarInt(string sql)
        {
            await using var command = new SqlCommand(sql, connection);
            return Convert.ToInt32(await command.ExecuteScalarAsync() ?? 0);
        }

        async Task<decimal> ScalarDecimal(string sql)
        {
            await using var command = new SqlCommand(sql, connection);
            var value = await command.ExecuteScalarAsync();
            return value is null or DBNull ? 0 : Convert.ToDecimal(value);
        }

        var students = await ScalarInt("SELECT COUNT(*) FROM dbo.Students;");
        var teachers = await ScalarInt("SELECT COUNT(*) FROM dbo.Staff WHERE IsTeacher = 1 AND LeavingDate IS NULL;");
        var staff = await ScalarInt("SELECT COUNT(*) FROM dbo.Staff WHERE LeavingDate IS NULL;");
        var sections = await ScalarInt("SELECT COUNT(*) FROM dbo.Sections;");
        var collected = await ScalarDecimal("SELECT ISNULL(SUM(Amount),0) FROM dbo.Payments;");
        var pending = await ScalarInt("SELECT COUNT(*) FROM dbo.FeeInvoices WHERE Status IN (N'Unpaid', N'Partial');");
        var studentMarked = await ScalarInt("SELECT COUNT(*) FROM dbo.StudentAttendance WHERE AttendanceDate = CONVERT(date, GETDATE());");
        var studentPresent = await ScalarInt("SELECT COUNT(*) FROM dbo.StudentAttendance WHERE AttendanceDate = CONVERT(date, GETDATE()) AND Status = 'P';");
        var staffMarked = await ScalarInt("SELECT COUNT(*) FROM dbo.StaffAttendance WHERE AttendanceDate = CONVERT(date, GETDATE());");
        var staffPresent = await ScalarInt("SELECT COUNT(*) FROM dbo.StaffAttendance WHERE AttendanceDate = CONVERT(date, GETDATE()) AND Status = 'P';");

        var admissions = new List<List<string>>();
        await using (var command = new SqlCommand("""
            SELECT TOP (6) a.AdmissionID, LTRIM(RTRIM(ISNULL(p.FirstName,N'') + N' ' + ISNULL(p.LastName,N''))), pr.Name, a.ApplicationDate, a.Status
            FROM dbo.Admissions a
            INNER JOIN dbo.Persons p ON p.PersonID = a.PersonID
            INNER JOIN dbo.Programs pr ON pr.ProgramID = a.ProgramID
            ORDER BY a.ApplicationDate DESC, a.AdmissionID DESC;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                admissions.Add(
                [
                    reader.GetInt32(0).ToString(CultureInfo.InvariantCulture),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetDateTime(3).ToString("dd MMM yyyy"),
                    reader.GetString(4)
                ]);
            }
        }

        var payments = new List<List<string>>();
        await using (var command = new SqlCommand("""
            SELECT TOP (6) p.PaymentID, i.InvoiceNo, p.Amount, p.PaymentDate, p.Method
            FROM dbo.Payments p
            INNER JOIN dbo.FeeInvoices i ON i.InvoiceID = p.InvoiceID
            ORDER BY p.PaymentDate DESC, p.PaymentID DESC;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                payments.Add(
                [
                    reader.GetInt32(0).ToString(CultureInfo.InvariantCulture),
                    reader.GetString(1),
                    "PKR " + reader.GetDecimal(2).ToString("N0"),
                    reader.GetDateTime(3).ToString("dd MMM yyyy"),
                    reader.GetString(4)
                ]);
            }
        }

        var monthLabels = new List<string>();
        var monthValues = new List<decimal>();
        await using (var command = new SqlCommand("""
            SELECT YEAR(PaymentDate) AS Y, MONTH(PaymentDate) AS M, SUM(Amount) AS Total
            FROM dbo.Payments
            GROUP BY YEAR(PaymentDate), MONTH(PaymentDate)
            ORDER BY Y, M;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                monthLabels.Add(CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedMonthName(reader.GetInt32(1)) + " " + reader.GetInt32(0));
                monthValues.Add(reader.GetDecimal(2));
            }
        }

        if (monthLabels.Count == 0)
        {
            monthLabels.AddRange(["No data"]);
            monthValues.Add(0);
        }

        var attendanceLabels = new List<string>();
        var present = new List<int>();
        var absent = new List<int>();
        var late = new List<int>();
        await using (var command = new SqlCommand("""
            SELECT AttendanceDate,
                   SUM(CASE WHEN Status = 'P' THEN 1 ELSE 0 END) AS PresentCount,
                   SUM(CASE WHEN Status = 'A' THEN 1 ELSE 0 END) AS AbsentCount,
                   SUM(CASE WHEN Status = 'L' THEN 1 ELSE 0 END) AS LateCount
            FROM dbo.StudentAttendance
            GROUP BY AttendanceDate
            ORDER BY AttendanceDate;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                attendanceLabels.Add(reader.GetDateTime(0).ToString("dd MMM"));
                present.Add(reader.GetInt32(1));
                absent.Add(reader.GetInt32(2));
                late.Add(reader.GetInt32(3));
            }
        }

        if (attendanceLabels.Count == 0)
        {
            attendanceLabels.Add("No data");
            present.Add(0);
            absent.Add(0);
            late.Add(0);
        }

        var enrollmentLabels = new List<string>();
        var enrollmentValues = new List<int>();
        await using (var command = new SqlCommand("""
            SELECT l.Name, COUNT(*) AS Total
            FROM dbo.Enrollments e
            INNER JOIN dbo.Sections s ON s.SectionID = e.SectionID
            INNER JOIN dbo.ProgramLevels l ON l.LevelID = s.LevelID
            GROUP BY l.Name, l.SortOrder
            ORDER BY l.SortOrder, l.Name;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                enrollmentLabels.Add(reader.GetString(0));
                enrollmentValues.Add(reader.GetInt32(1));
            }
        }

        if (enrollmentLabels.Count == 0)
        {
            enrollmentLabels.Add("No data");
            enrollmentValues.Add(0);
        }

        string Percent(int part, int total) => total == 0 ? "0%" : Math.Round(part * 100m / total) + "%";

        return new AdminDashboardViewModel
        {
            Stats =
            [
                new StatCard { Label = "Total Students", Value = students.ToString("N0"), Hint = "Registered in SchoolMS2", Icon = "bi-mortarboard", Tone = "navy" },
                new StatCard { Label = "Total Teachers", Value = teachers.ToString("N0"), Hint = "Active teaching staff", Icon = "bi-person-workspace", Tone = "blue" },
                new StatCard { Label = "Total Staff", Value = staff.ToString("N0"), Hint = "Including support staff", Icon = "bi-people", Tone = "teal" },
                new StatCard { Label = "Total Sections", Value = sections.ToString("N0"), Hint = "Current program sections", Icon = "bi-building", Tone = "gold" },
                new StatCard { Label = "Total Fee Collection", Value = "PKR " + collected.ToString("N0"), Hint = "Recorded payments", Icon = "bi-cash-stack", Tone = "green" },
                new StatCard { Label = "Pending Invoices", Value = pending.ToString("N0"), Hint = "Unpaid or partial invoices", Icon = "bi-exclamation-circle", Tone = "orange" },
                new StatCard { Label = "Today's Student Attendance", Value = Percent(studentPresent, studentMarked), Hint = studentPresent + " present of " + studentMarked, Icon = "bi-calendar-check", Tone = "blue" },
                new StatCard { Label = "Today's Staff Attendance", Value = Percent(staffPresent, staffMarked), Hint = staffPresent + " present of " + staffMarked, Icon = "bi-person-check", Tone = "navy" }
            ],
            RecentAdmissions = new DashboardTable
            {
                Title = "Recent Admissions",
                LinkText = "View all",
                LinkUrl = "/Admin/Admissions",
                Columns = ["Admission ID", "Applicant", "Program", "Applied On", "Status"],
                Rows = admissions
            },
            RecentPayments = new DashboardTable
            {
                Title = "Recent Fee Payments",
                LinkText = "View all",
                LinkUrl = "/Admin/Payments",
                Columns = ["Payment", "Invoice", "Amount", "Date", "Method"],
                Rows = payments
            },
            FeeChartJson = JsonSerializer.Serialize(new { labels = monthLabels, values = monthValues }),
            AttendanceChartJson = JsonSerializer.Serialize(new { labels = attendanceLabels, present, absent, late }),
            EnrollmentChartJson = JsonSerializer.Serialize(new { labels = enrollmentLabels, values = enrollmentValues })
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
