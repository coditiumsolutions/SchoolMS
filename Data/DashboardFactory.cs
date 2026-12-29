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
                new StatCard { Label = "Total Students", Value = "0", Hint = "Registered in EMS", Icon = "bi-mortarboard", Tone = "navy" },
                new StatCard { Label = "Total Staff", Value = "0", Hint = "Active staff", Icon = "bi-people", Tone = "teal" },
                new StatCard { Label = "Total Classes", Value = "0", Hint = "Current classes", Icon = "bi-building", Tone = "gold" },
                new StatCard { Label = "Total Campuses", Value = "0", Hint = "Active campuses", Icon = "bi-diagram-3", Tone = "blue" },
                new StatCard { Label = "Total Fee Collection", Value = "PKR 0", Hint = "Received payments", Icon = "bi-cash-stack", Tone = "green" },
                new StatCard { Label = "Outstanding Fees", Value = "PKR 0", Hint = "Unpaid balance", Icon = "bi-exclamation-circle", Tone = "orange" },
                new StatCard { Label = "Today's Student Attendance", Value = "0%", Hint = "0 present of 0", Icon = "bi-calendar-check", Tone = "blue" },
                new StatCard { Label = "Active Enrollments", Value = "0", Hint = "Currently studying", Icon = "bi-journal-check", Tone = "navy" }
            ],
            RecentAdmissions = EmptyTable("Recent Enrollments", "/Admin/enrollments", ["Enrollment", "Student", "Class", "Start Date", "Status"]),
            RecentPayments = EmptyTable("Recent Fee Payments", "/Admin/payments", ["Payment", "Fee", "Amount", "Date", "Method"]),
            FeeChartJson = JsonSerializer.Serialize(new { labels = new[] { "No data" }, values = new[] { 0 } }),
            AttendanceChartJson = JsonSerializer.Serialize(new { labels = new[] { "No data" }, present = new[] { 0 }, absent = new[] { 0 }, late = new[] { 0 } }),
            EnrollmentChartJson = JsonSerializer.Serialize(new { labels = new[] { "No data" }, values = new[] { 0 } })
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

        var students = await ScalarInt("SELECT COUNT(*) FROM dbo.students;");
        var staff = await ScalarInt("SELECT COUNT(*) FROM dbo.staff WHERE is_active = 1;");
        var classes = await ScalarInt("SELECT COUNT(*) FROM dbo.classes;");
        var campuses = await ScalarInt("SELECT COUNT(*) FROM dbo.campuses WHERE is_active = 1;");
        var collected = await ScalarDecimal("SELECT ISNULL(SUM(amount),0) FROM dbo.payments WHERE status = N'received';");
        var billed = await ScalarDecimal("SELECT ISNULL(SUM(amount - discount + fine),0) FROM dbo.fees;");
        var outstanding = Math.Max(0, billed - collected);
        var studentMarked = await ScalarInt("SELECT COUNT(*) FROM dbo.attendance WHERE attendance_date = CONVERT(date, GETDATE());");
        var studentPresent = await ScalarInt("SELECT COUNT(*) FROM dbo.attendance WHERE attendance_date = CONVERT(date, GETDATE()) AND status = N'present';");
        var studying = await ScalarInt("SELECT COUNT(*) FROM dbo.enrollments WHERE status = N'studying';");

        var enrollments = new List<List<string>>();
        await using (var command = new SqlCommand("""
            SELECT TOP (6) e.id, LTRIM(RTRIM(ISNULL(s.first_name,N'') + N' ' + ISNULL(s.last_name,N''))), c.name + N'-' + c.section, e.start_date, e.status
            FROM dbo.enrollments e
            INNER JOIN dbo.students s ON s.id = e.student_id
            INNER JOIN dbo.classes c ON c.id = e.class_id
            ORDER BY e.start_date DESC, e.id DESC;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                enrollments.Add(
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
            SELECT TOP (6) p.id, f.title, p.amount, p.paid_date, p.payment_method
            FROM dbo.payments p
            INNER JOIN dbo.fees f ON f.id = p.fee_id
            ORDER BY p.paid_date DESC, p.id DESC;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                payments.Add(
                [
                    Convert.ToString(reader.GetValue(0), CultureInfo.InvariantCulture) ?? "",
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
            SELECT YEAR(paid_date) AS Y, MONTH(paid_date) AS M, SUM(amount) AS Total
            FROM dbo.payments
            WHERE status = N'received'
            GROUP BY YEAR(paid_date), MONTH(paid_date)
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
            monthLabels.Add("No data");
            monthValues.Add(0);
        }

        var attendanceLabels = new List<string>();
        var present = new List<int>();
        var absent = new List<int>();
        var late = new List<int>();
        await using (var command = new SqlCommand("""
            SELECT attendance_date,
                   SUM(CASE WHEN status = N'present' THEN 1 ELSE 0 END) AS PresentCount,
                   SUM(CASE WHEN status = N'absent' THEN 1 ELSE 0 END) AS AbsentCount,
                   SUM(CASE WHEN status = N'late' THEN 1 ELSE 0 END) AS LateCount
            FROM dbo.attendance
            GROUP BY attendance_date
            ORDER BY attendance_date;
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
            SELECT c.name + N'-' + c.section, COUNT(*) AS Total
            FROM dbo.enrollments e
            INNER JOIN dbo.classes c ON c.id = e.class_id
            GROUP BY c.name, c.section
            ORDER BY c.name, c.section;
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
                new StatCard { Label = "Total Students", Value = students.ToString("N0"), Hint = "Registered in EMS", Icon = "bi-mortarboard", Tone = "navy" },
                new StatCard { Label = "Total Staff", Value = staff.ToString("N0"), Hint = "Active staff", Icon = "bi-people", Tone = "teal" },
                new StatCard { Label = "Total Classes", Value = classes.ToString("N0"), Hint = "Campus class sections", Icon = "bi-building", Tone = "gold" },
                new StatCard { Label = "Total Campuses", Value = campuses.ToString("N0"), Hint = "Active campuses", Icon = "bi-diagram-3", Tone = "blue" },
                new StatCard { Label = "Total Fee Collection", Value = "PKR " + collected.ToString("N0"), Hint = "Received payments", Icon = "bi-cash-stack", Tone = "green" },
                new StatCard { Label = "Outstanding Fees", Value = "PKR " + outstanding.ToString("N0"), Hint = "Billed minus received", Icon = "bi-exclamation-circle", Tone = "orange" },
                new StatCard { Label = "Today's Student Attendance", Value = Percent(studentPresent, studentMarked), Hint = studentPresent + " present of " + studentMarked, Icon = "bi-calendar-check", Tone = "blue" },
                new StatCard { Label = "Active Enrollments", Value = studying.ToString("N0"), Hint = "Currently studying", Icon = "bi-journal-check", Tone = "navy" }
            ],
            RecentAdmissions = new DashboardTable
            {
                Title = "Recent Enrollments",
                LinkText = "View all",
                LinkUrl = "/Admin/enrollments",
                Columns = ["Enrollment", "Student", "Class", "Start Date", "Status"],
                Rows = enrollments
            },
            RecentPayments = new DashboardTable
            {
                Title = "Recent Fee Payments",
                LinkText = "View all",
                LinkUrl = "/Admin/payments",
                Columns = ["Payment", "Fee", "Amount", "Date", "Method"],
                Rows = payments
            },
            FeeChartJson = JsonSerializer.Serialize(new { labels = monthLabels, values = monthValues }),
            AttendanceChartJson = JsonSerializer.Serialize(new { labels = attendanceLabels, present, absent, late }),
            EnrollmentChartJson = JsonSerializer.Serialize(new { labels = enrollmentLabels, values = enrollmentValues })
        };
    }

    public static TeacherDashboardViewModel Teacher() => new()
    {
        Stats =
        [
            new StatCard { Label = "Assigned Classes", Value = "0", Hint = "From EMS classes", Icon = "bi-easel", Tone = "navy" },
            new StatCard { Label = "Total Students", Value = "0", Hint = "Across assigned classes", Icon = "bi-people", Tone = "blue" },
            new StatCard { Label = "Today's Classes", Value = "0", Hint = "Timetable periods", Icon = "bi-clock-history", Tone = "teal" },
            new StatCard { Label = "Attendance Marked Today", Value = "0", Hint = "EMS attendance rows", Icon = "bi-clipboard-check", Tone = "green" },
            new StatCard { Label = "Upcoming Examinations", Value = "0", Hint = "Scheduled exams", Icon = "bi-journal-text", Tone = "gold" }
        ],
        TodaySchedule = EmptyTable("Today's Class Schedule", "/Teacher/ClassTimetable", ["Period", "Time", "Class", "Subject", "Room"]),
        RecentAttendance = EmptyTable("Recent Attendance", "/Teacher/AttendanceHistory", ["Date", "Class", "Present", "Absent", "Late"]),
        UpcomingExams = EmptyTable("Upcoming Exams", "/Teacher/ExamSchedule", ["Exam", "Class", "Subject", "Date"]),
        Announcements = EmptyTable("Recent Modules", "/Teacher/Announcements", ["Title", "Audience", "Date"])
    };

    public static async Task<TeacherDashboardViewModel> TeacherAsync(DbConnectionFactory db)
    {
        await using var connection = db.Create();
        await connection.OpenAsync();

        async Task<int> ScalarInt(string sql)
        {
            await using var command = new SqlCommand(sql, connection);
            return Convert.ToInt32(await command.ExecuteScalarAsync() ?? 0);
        }

        var classes = await ScalarInt("SELECT COUNT(*) FROM dbo.classes;");
        var students = await ScalarInt("SELECT COUNT(*) FROM dbo.enrollments WHERE status = N'studying';");
        var todayPeriods = await ScalarInt("SELECT COUNT(*) FROM dbo.timetable WHERE day_of_week = LEFT(DATENAME(weekday, GETDATE()), 3);");
        var marked = await ScalarInt("SELECT COUNT(*) FROM dbo.attendance WHERE attendance_date = CONVERT(date, GETDATE());");
        var exams = await ScalarInt("SELECT COUNT(*) FROM dbo.exams WHERE start_date IS NULL OR start_date >= CONVERT(date, GETDATE());");

        var schedule = new List<List<string>>();
        await using (var command = new SqlCommand("""
            SELECT TOP (8) t.start_time, t.end_time, c.name + N'-' + c.section, s.name, ISNULL(t.room, N'-')
            FROM dbo.timetable t
            INNER JOIN dbo.subjects s ON s.id = t.subject_id
            INNER JOIN dbo.classes c ON c.id = s.class_id
            WHERE t.day_of_week = LEFT(DATENAME(weekday, GETDATE()), 3)
            ORDER BY t.start_time;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            var period = 1;
            while (await reader.ReadAsync())
            {
                schedule.Add(
                [
                    "Period " + period++,
                    reader.GetTimeSpan(0).ToString(@"hh\:mm") + " - " + reader.GetTimeSpan(1).ToString(@"hh\:mm"),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4)
                ]);
            }
        }

        var attendance = new List<List<string>>();
        await using (var command = new SqlCommand("""
            SELECT TOP (6) a.attendance_date, c.name + N'-' + c.section,
                   SUM(CASE WHEN a.status = N'present' THEN 1 ELSE 0 END),
                   SUM(CASE WHEN a.status = N'absent' THEN 1 ELSE 0 END),
                   SUM(CASE WHEN a.status = N'late' THEN 1 ELSE 0 END)
            FROM dbo.attendance a
            INNER JOIN dbo.classes c ON c.id = a.class_id
            GROUP BY a.attendance_date, c.name, c.section
            ORDER BY a.attendance_date DESC;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                attendance.Add(
                [
                    reader.GetDateTime(0).ToString("dd MMM yyyy"),
                    reader.GetString(1),
                    reader.GetInt32(2).ToString(CultureInfo.InvariantCulture),
                    reader.GetInt32(3).ToString(CultureInfo.InvariantCulture),
                    reader.GetInt32(4).ToString(CultureInfo.InvariantCulture)
                ]);
            }
        }

        var upcoming = new List<List<string>>();
        await using (var command = new SqlCommand("""
            SELECT TOP (6) e.name, c.name + N'-' + c.section, s.name, es.exam_date
            FROM dbo.exam_subjects es
            INNER JOIN dbo.exams e ON e.id = es.exam_id
            INNER JOIN dbo.subjects s ON s.id = es.subject_id
            INNER JOIN dbo.classes c ON c.id = s.class_id
            ORDER BY es.exam_date, e.id;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                upcoming.Add(
                [
                    reader.GetString(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.IsDBNull(3) ? "-" : reader.GetDateTime(3).ToString("dd MMM yyyy")
                ]);
            }
        }

        return new TeacherDashboardViewModel
        {
            Stats =
            [
                new StatCard { Label = "Assigned Classes", Value = classes.ToString("N0"), Hint = "EMS classes", Icon = "bi-easel", Tone = "navy" },
                new StatCard { Label = "Total Students", Value = students.ToString("N0"), Hint = "Studying enrollments", Icon = "bi-people", Tone = "blue" },
                new StatCard { Label = "Today's Classes", Value = todayPeriods.ToString("N0"), Hint = "Timetable periods today", Icon = "bi-clock-history", Tone = "teal" },
                new StatCard { Label = "Attendance Marked Today", Value = marked.ToString("N0"), Hint = "EMS attendance rows", Icon = "bi-clipboard-check", Tone = "green" },
                new StatCard { Label = "Upcoming Examinations", Value = exams.ToString("N0"), Hint = "Open or future exams", Icon = "bi-journal-text", Tone = "gold" }
            ],
            TodaySchedule = new DashboardTable { Title = "Today's Class Schedule", LinkText = "Full timetable", LinkUrl = "/Teacher/ClassTimetable", Columns = ["Period", "Time", "Class", "Subject", "Room"], Rows = schedule },
            RecentAttendance = new DashboardTable { Title = "Recent Attendance", LinkText = "History", LinkUrl = "/Teacher/AttendanceHistory", Columns = ["Date", "Class", "Present", "Absent", "Late"], Rows = attendance },
            UpcomingExams = new DashboardTable { Title = "Upcoming Exams", LinkText = "Exam schedule", LinkUrl = "/Teacher/ExamSchedule", Columns = ["Exam", "Class", "Subject", "Date"], Rows = upcoming },
            Announcements = EmptyTable("Campus Modules", "/Admin/modules", ["Title", "Audience", "Date"])
        };
    }

    public static StudentDashboardViewModel Student() => new()
    {
        Stats =
        [
            new StatCard { Label = "Current Class", Value = "-", Hint = "EMS enrollment", Icon = "bi-easel", Tone = "navy" },
            new StatCard { Label = "Attendance Percentage", Value = "0%", Hint = "EMS attendance", Icon = "bi-calendar2-check", Tone = "green" },
            new StatCard { Label = "Total Fee", Value = "PKR 0", Hint = "EMS fees", Icon = "bi-wallet2", Tone = "blue" },
            new StatCard { Label = "Paid Fee", Value = "PKR 0", Hint = "EMS payments", Icon = "bi-check2-circle", Tone = "teal" },
            new StatCard { Label = "Outstanding Fee", Value = "PKR 0", Hint = "EMS balance", Icon = "bi-cash-coin", Tone = "gold" },
            new StatCard { Label = "Upcoming Exams", Value = "0", Hint = "EMS exam subjects", Icon = "bi-journal-bookmark", Tone = "orange" }
        ],
        WeeklyTimetable = EmptyTable("Weekly Timetable", "/Student/MyTimetable", ["Day", "Period 1", "Period 2", "Period 3", "Period 4"]),
        RecentAttendance = EmptyTable("Recent Attendance", "/Student/MyAttendance", ["Date", "Status", "Class"]),
        LatestResults = EmptyTable("Latest Examination Results", "/Student/MyResults", ["Subject", "Marks", "Grade", "Status"]),
        Announcements = EmptyTable("Available Modules", "/Student/Announcements", ["Title", "Date"]),
        PaidPercent = 0,
        TotalFee = "PKR 0",
        PaidFee = "PKR 0",
        OutstandingFee = "PKR 0"
    };

    public static async Task<StudentDashboardViewModel> StudentAsync(DbConnectionFactory db)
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

        string className = "-";
        await using (var command = new SqlCommand("""
            SELECT TOP (1) c.name + N'-' + c.section
            FROM dbo.enrollments e
            INNER JOIN dbo.classes c ON c.id = e.class_id
            WHERE e.status = N'studying'
            ORDER BY e.id DESC;
            """, connection))
        {
            var value = await command.ExecuteScalarAsync();
            if (value is string text && !string.IsNullOrWhiteSpace(text)) className = text;
        }

        var marked = await ScalarInt("SELECT COUNT(*) FROM dbo.attendance;");
        var present = await ScalarInt("SELECT COUNT(*) FROM dbo.attendance WHERE status IN (N'present', N'late');");
        var totalFee = await ScalarDecimal("SELECT ISNULL(SUM(amount - discount + fine),0) FROM dbo.fees;");
        var paidFee = await ScalarDecimal("SELECT ISNULL(SUM(amount),0) FROM dbo.payments WHERE status = N'received';");
        var outstanding = Math.Max(0, totalFee - paidFee);
        var upcoming = await ScalarInt("SELECT COUNT(*) FROM dbo.exam_subjects;");
        var paidPercent = totalFee <= 0 ? 0 : (int)Math.Round(paidFee * 100m / totalFee);

        var attendanceRows = new List<List<string>>();
        await using (var command = new SqlCommand("""
            SELECT TOP (6) a.attendance_date, a.status, c.name + N'-' + c.section
            FROM dbo.attendance a
            INNER JOIN dbo.classes c ON c.id = a.class_id
            ORDER BY a.attendance_date DESC, a.id DESC;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                attendanceRows.Add([reader.GetDateTime(0).ToString("dd MMM yyyy"), reader.GetString(1), reader.GetString(2)]);
            }
        }

        var resultRows = new List<List<string>>();
        await using (var command = new SqlCommand("""
            SELECT TOP (6) s.name, r.obtained_marks, es.total_marks, r.is_absent
            FROM dbo.results r
            INNER JOIN dbo.exam_subjects es ON es.id = r.exam_subject_id
            INNER JOIN dbo.subjects s ON s.id = es.subject_id
            ORDER BY r.id DESC;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                var absent = reader.GetBoolean(3);
                var obtained = reader.IsDBNull(1) ? 0 : reader.GetDecimal(1);
                var total = reader.GetDecimal(2);
                resultRows.Add(
                [
                    reader.GetString(0),
                    absent ? "Absent" : obtained.ToString("0.##") + "/" + total.ToString("0.##"),
                    absent || total == 0 ? "-" : Grade(obtained * 100m / total),
                    absent ? "Absent" : obtained >= total * 0.4m ? "Pass" : "Fail"
                ]);
            }
        }

        string Percent(int part, int total) => total == 0 ? "0%" : Math.Round(part * 100m / total) + "%";

        return new StudentDashboardViewModel
        {
            Stats =
            [
                new StatCard { Label = "Current Class", Value = className, Hint = "Latest studying enrollment", Icon = "bi-easel", Tone = "navy" },
                new StatCard { Label = "Attendance Percentage", Value = Percent(present, marked), Hint = "Present or late of marked days", Icon = "bi-calendar2-check", Tone = "green" },
                new StatCard { Label = "Total Fee", Value = "PKR " + totalFee.ToString("N0"), Hint = "EMS fee records", Icon = "bi-wallet2", Tone = "blue" },
                new StatCard { Label = "Paid Fee", Value = "PKR " + paidFee.ToString("N0"), Hint = "Received payments", Icon = "bi-check2-circle", Tone = "teal" },
                new StatCard { Label = "Outstanding Fee", Value = "PKR " + outstanding.ToString("N0"), Hint = "Remaining balance", Icon = "bi-cash-coin", Tone = "gold" },
                new StatCard { Label = "Upcoming Exams", Value = upcoming.ToString("N0"), Hint = "Exam subject papers", Icon = "bi-journal-bookmark", Tone = "orange" }
            ],
            WeeklyTimetable = EmptyTable("Weekly Timetable", "/Student/MyTimetable", ["Day", "Period 1", "Period 2", "Period 3", "Period 4"]),
            RecentAttendance = new DashboardTable { Title = "Recent Attendance", LinkText = "My attendance", LinkUrl = "/Student/MyAttendance", Columns = ["Date", "Status", "Class"], Rows = attendanceRows },
            LatestResults = new DashboardTable { Title = "Latest Examination Results", LinkText = "My results", LinkUrl = "/Student/MyResults", Columns = ["Subject", "Marks", "Grade", "Status"], Rows = resultRows },
            Announcements = EmptyTable("Available Modules", "/Student/Announcements", ["Title", "Date"]),
            PaidPercent = paidPercent,
            TotalFee = "PKR " + totalFee.ToString("N0"),
            PaidFee = "PKR " + paidFee.ToString("N0"),
            OutstandingFee = "PKR " + outstanding.ToString("N0")
        };
    }

    private static DashboardTable EmptyTable(string title, string url, string[] columns) => new()
    {
        Title = title,
        LinkText = "View all",
        LinkUrl = url,
        Columns = [.. columns],
        Rows = []
    };

    private static string Grade(decimal percent) => percent switch
    {
        >= 90 => "A+",
        >= 80 => "A",
        >= 70 => "B",
        >= 60 => "C",
        >= 50 => "D",
        _ => "F"
    };
}
