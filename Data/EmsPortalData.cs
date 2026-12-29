using System.Globalization;
using Microsoft.Data.SqlClient;
using SchoolMS.Models;
using static SchoolMS.Data.ModuleFactory;

namespace SchoolMS.Data;

public static class EmsPortalData
{
    public static async Task<ModulePageViewModel?> TeacherPageAsync(DbConnectionFactory db, string key) => key switch
    {
        "MyClasses" => await PageAsync(db, "MyClasses", "My Classes", "Classes currently stored in EMS.", "bi-easel", "My Classes", "/Teacher/Dashboard",
            ["Class", "Section", "Campus", "Academic Year", "Class Teacher", "Students"],
            """
            SELECT c.id, c.name, c.section, ISNULL(cp.name, N''), ISNULL(y.name, N''), ISNULL(st.full_name, N'-'),
                   (SELECT COUNT(*) FROM dbo.enrollments e WHERE e.class_id = c.id AND e.status = N'studying')
            FROM dbo.classes c
            LEFT JOIN dbo.campuses cp ON cp.id = c.campus_id
            LEFT JOIN dbo.academic_years y ON y.id = c.academic_year_id
            LEFT JOIN dbo.staff st ON st.id = c.class_teacher_id
            ORDER BY c.name, c.section;
            """),
        "MyStudents" => await PageAsync(db, "MyStudents", "My Students", "Students enrolled in EMS classes.", "bi-people", "My Classes", "/Teacher/Dashboard",
            ["Admission No", "Student", "Class", "Section", "Guardian", "Status"],
            """
            SELECT s.id, s.admission_no, LTRIM(RTRIM(ISNULL(s.first_name,N'') + N' ' + ISNULL(s.last_name,N''))), ISNULL(c.name, N'-'), ISNULL(c.section, N'-'), ISNULL(s.guardian_name, N'-'), s.status
            FROM dbo.students s
            LEFT JOIN dbo.enrollments e ON e.student_id = s.id AND e.status = N'studying'
            LEFT JOIN dbo.classes c ON c.id = e.class_id
            ORDER BY s.admission_no;
            """),
        "Subjects" => await PageAsync(db, "Subjects", "Subjects", "Subjects assigned to EMS classes.", "bi-book", "My Classes", "/Teacher/Dashboard",
            ["Subject", "Code", "Class", "Teacher", "Status"],
            """
            SELECT s.id, s.name, ISNULL(s.code, N'-'), c.name + N'-' + c.section, ISNULL(st.full_name, N'-'), N'Active'
            FROM dbo.subjects s
            INNER JOIN dbo.classes c ON c.id = s.class_id
            LEFT JOIN dbo.staff st ON st.id = s.teacher_id
            ORDER BY c.name, s.name;
            """),
        "AttendanceHistory" => await PageAsync(db, "AttendanceHistory", "Attendance History", "Attendance records stored in EMS.", "bi-clock-history", "Attendance", "/Teacher/Dashboard",
            ["Date", "Class", "Section", "Present", "Absent", "Late"],
            """
            SELECT MIN(a.id), CONVERT(nvarchar(11), a.attendance_date, 106), c.name, c.section,
                   SUM(CASE WHEN a.status = N'present' THEN 1 ELSE 0 END),
                   SUM(CASE WHEN a.status = N'absent' THEN 1 ELSE 0 END),
                   SUM(CASE WHEN a.status = N'late' THEN 1 ELSE 0 END)
            FROM dbo.attendance a
            INNER JOIN dbo.classes c ON c.id = a.class_id
            GROUP BY a.attendance_date, c.name, c.section
            ORDER BY a.attendance_date DESC;
            """),
        "ExamSchedule" => await PageAsync(db, "ExamSchedule", "Exam Schedule", "Examination papers from EMS.", "bi-calendar-event", "Examinations", "/Teacher/Dashboard",
            ["Exam", "Class", "Subject", "Date", "Total Marks", "Passing Marks"],
            """
            SELECT es.id, e.name, c.name + N'-' + c.section, s.name, es.exam_date, es.total_marks, es.passing_marks
            FROM dbo.exam_subjects es
            INNER JOIN dbo.exams e ON e.id = es.exam_id
            INNER JOIN dbo.subjects s ON s.id = es.subject_id
            INNER JOIN dbo.classes c ON c.id = s.class_id
            ORDER BY es.exam_date, e.name;
            """),
        "StudentResults" => await PageAsync(db, "StudentResults", "Student Results", "Compiled EMS examination results.", "bi-clipboard-data", "Examinations", "/Teacher/Dashboard",
            ["Student", "Exam", "Subject", "Obtained", "Grade", "Status"],
            """
            SELECT r.id, LTRIM(RTRIM(ISNULL(st.first_name,N'') + N' ' + ISNULL(st.last_name,N''))), e.name, s.name,
                   r.obtained_marks, es.total_marks, r.is_absent
            FROM dbo.results r
            INNER JOIN dbo.students st ON st.id = r.student_id
            INNER JOIN dbo.exam_subjects es ON es.id = r.exam_subject_id
            INNER JOIN dbo.exams e ON e.id = es.exam_id
            INNER JOIN dbo.subjects s ON s.id = es.subject_id
            ORDER BY r.id DESC;
            """, resultMode: true),
        "Announcements" => await ModulesPageAsync(db, "Announcements", "Modules", "EMS application modules available to this campus.", "/Teacher/Dashboard", "Communication"),
        "Notifications" => await ModulesPageAsync(db, "Notifications", "Notifications", "EMS does not store a notifications table. Module access records are shown instead.", "/Teacher/Dashboard", "Communication"),
        _ => null
    };

    public static async Task<ModulePageViewModel?> StudentPageAsync(DbConnectionFactory db, string key) => key switch
    {
        "MyClass" => await PageAsync(db, "MyClass", "My Class", "Current EMS class and section details.", "bi-easel", "My Academic Information", "/Student/Dashboard",
            ["Class", "Section", "Class Teacher", "Campus", "Session", "Students"],
            """
            SELECT c.id, c.name, c.section, ISNULL(st.full_name, N'-'), ISNULL(cp.name, N'-'), ISNULL(y.name, N'-'),
                   (SELECT COUNT(*) FROM dbo.enrollments e WHERE e.class_id = c.id AND e.status = N'studying')
            FROM dbo.classes c
            LEFT JOIN dbo.staff st ON st.id = c.class_teacher_id
            LEFT JOIN dbo.campuses cp ON cp.id = c.campus_id
            LEFT JOIN dbo.academic_years y ON y.id = c.academic_year_id
            ORDER BY c.name, c.section;
            """),
        "MySubjects" => await PageAsync(db, "MySubjects", "My Subjects", "Subjects assigned to EMS classes.", "bi-book", "My Academic Information", "/Student/Dashboard",
            ["Subject", "Code", "Teacher", "Class", "Status"],
            """
            SELECT s.id, s.name, ISNULL(s.code, N'-'), ISNULL(st.full_name, N'-'), c.name + N'-' + c.section, N'Active'
            FROM dbo.subjects s
            INNER JOIN dbo.classes c ON c.id = s.class_id
            LEFT JOIN dbo.staff st ON st.id = s.teacher_id
            ORDER BY s.name;
            """),
        "MyAttendance" => await PageAsync(db, "MyAttendance", "My Attendance", "Daily attendance records from EMS.", "bi-calendar-check", "Attendance", "/Student/Dashboard",
            ["Date", "Class", "Section", "Status", "Student"],
            """
            SELECT a.id, CONVERT(nvarchar(11), a.attendance_date, 106), c.name, c.section, a.status,
                   LTRIM(RTRIM(ISNULL(s.first_name,N'') + N' ' + ISNULL(s.last_name,N'')))
            FROM dbo.attendance a
            INNER JOIN dbo.classes c ON c.id = a.class_id
            INNER JOIN dbo.students s ON s.id = a.student_id
            ORDER BY a.attendance_date DESC, a.id DESC;
            """),
        "FeeVouchers" => await PageAsync(db, "FeeVouchers", "My Fee Vouchers", "Fee records issued in EMS.", "bi-file-earmark-text", "Fees", "/Student/Dashboard",
            ["Fee", "Year", "Amount (PKR)", "Due Date", "Student"],
            """
            SELECT f.id, f.title, ISNULL(y.name, N'-'), CONVERT(nvarchar(20), f.amount - f.discount + f.fine), CONVERT(nvarchar(11), f.due_date, 106),
                   LTRIM(RTRIM(ISNULL(s.first_name,N'') + N' ' + ISNULL(s.last_name,N'')))
            FROM dbo.fees f
            INNER JOIN dbo.students s ON s.id = f.student_id
            LEFT JOIN dbo.academic_years y ON y.id = f.academic_year_id
            ORDER BY f.due_date DESC, f.id DESC;
            """),
        "PaymentHistory" => await PageAsync(db, "PaymentHistory", "Payment History", "Payments recorded against EMS fees.", "bi-credit-card", "Fees", "/Student/Dashboard",
            ["Payment", "Fee", "Amount (PKR)", "Paid On", "Method", "Status"],
            """
            SELECT p.id, CONVERT(nvarchar(20), p.id), f.title, CONVERT(nvarchar(20), p.amount), CONVERT(nvarchar(11), p.paid_date, 106), p.payment_method, p.status
            FROM dbo.payments p
            INNER JOIN dbo.fees f ON f.id = p.fee_id
            ORDER BY p.paid_date DESC, p.id DESC;
            """),
        "OutstandingFees" => await PageAsync(db, "OutstandingFees", "Outstanding Fees", "EMS fee items with remaining balances.", "bi-exclamation-circle", "Fees", "/Student/Dashboard",
            ["Fee", "Year", "Amount (PKR)", "Paid (PKR)", "Due Date"],
            """
            SELECT f.id, f.title, ISNULL(y.name, N'-'),
                   CONVERT(nvarchar(20), f.amount - f.discount + f.fine),
                   CONVERT(nvarchar(20), ISNULL((SELECT SUM(p.amount) FROM dbo.payments p WHERE p.fee_id = f.id AND p.status = N'received'), 0)),
                   CONVERT(nvarchar(11), f.due_date, 106)
            FROM dbo.fees f
            LEFT JOIN dbo.academic_years y ON y.id = f.academic_year_id
            WHERE (f.amount - f.discount + f.fine) > ISNULL((SELECT SUM(p.amount) FROM dbo.payments p WHERE p.fee_id = f.id AND p.status = N'received'), 0)
            ORDER BY f.due_date;
            """),
        "ExamSchedule" => await PageAsync(db, "ExamSchedule", "Exam Schedule", "Examination papers from EMS.", "bi-calendar-event", "Examinations", "/Student/Dashboard",
            ["Exam", "Subject", "Date", "Class", "Total Marks"],
            """
            SELECT es.id, e.name, s.name, es.exam_date, c.name + N'-' + c.section, es.total_marks
            FROM dbo.exam_subjects es
            INNER JOIN dbo.exams e ON e.id = es.exam_id
            INNER JOIN dbo.subjects s ON s.id = es.subject_id
            INNER JOIN dbo.classes c ON c.id = s.class_id
            ORDER BY es.exam_date, e.name;
            """),
        "MyResults" => await PageAsync(db, "MyResults", "My Results", "Published EMS examination results.", "bi-clipboard-data", "Examinations", "/Student/Dashboard",
            ["Exam", "Subject", "Marks", "Grade", "Status"],
            """
            SELECT r.id, e.name, s.name, r.obtained_marks, es.total_marks, r.is_absent
            FROM dbo.results r
            INNER JOIN dbo.exam_subjects es ON es.id = r.exam_subject_id
            INNER JOIN dbo.exams e ON e.id = es.exam_id
            INNER JOIN dbo.subjects s ON s.id = es.subject_id
            ORDER BY r.id DESC;
            """, studentResultMode: true),
        "Announcements" => await ModulesPageAsync(db, "Announcements", "Modules", "EMS application modules.", "/Student/Dashboard", "Communication"),
        "Notifications" => await ModulesPageAsync(db, "Notifications", "Notifications", "EMS does not store a notifications table. Module records are shown instead.", "/Student/Dashboard", "Communication"),
        _ => null
    };

    public static async Task<TimetableGridViewModel> TimetableAsync(DbConnectionFactory db, string title, string subtitle)
    {
        var days = new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
        var slots = new SortedDictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
        await using var connection = db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT t.day_of_week, t.start_time, t.end_time, c.name + N'-' + c.section + N' ' + s.name, ISNULL(t.room, N'')
            FROM dbo.timetable t
            INNER JOIN dbo.subjects s ON s.id = t.subject_id
            INNER JOIN dbo.classes c ON c.id = s.class_id
            ORDER BY t.start_time, t.day_of_week;
            """, connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var time = reader.GetTimeSpan(1).ToString(@"hh\:mm") + " - " + reader.GetTimeSpan(2).ToString(@"hh\:mm");
            if (!slots.ContainsKey(time))
            {
                slots[time] = days.ToDictionary(d => d, _ => "Free");
            }

            var day = reader.GetString(0);
            var cell = reader.GetString(3);
            var room = reader.GetString(4);
            if (!string.IsNullOrWhiteSpace(room)) cell += " · " + room;
            if (slots[time].ContainsKey(day)) slots[time][day] = cell;
        }

        var rows = new List<TimetableGridRow>();
        var period = 1;
        foreach (var slot in slots)
        {
            rows.Add(new TimetableGridRow
            {
                Period = "Period " + period++,
                Time = slot.Key,
                Cells = days.Select(day => slot.Value[day]).ToList()
            });
        }

        return new TimetableGridViewModel
        {
            Title = title,
            Subtitle = subtitle,
            Days = [.. days],
            Rows = rows
        };
    }

    public static async Task<AttendanceMarkViewModel> MarkAttendanceAsync(DbConnectionFactory db)
    {
        var students = new List<AttendanceStudentRow>();
        string className = "-";
        string section = "-";
        await using var connection = db.Create();
        await connection.OpenAsync();
        await using (var command = new SqlCommand("""
            SELECT TOP (1) c.name, c.section
            FROM dbo.classes c
            ORDER BY c.id;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            if (await reader.ReadAsync())
            {
                className = reader.GetString(0);
                section = reader.GetString(1);
            }
        }

        await using (var command = new SqlCommand("""
            SELECT ISNULL(e.roll_no, s.admission_no), LTRIM(RTRIM(ISNULL(s.first_name,N'') + N' ' + ISNULL(s.last_name,N'')))
            FROM dbo.enrollments e
            INNER JOIN dbo.students s ON s.id = e.student_id
            INNER JOIN dbo.classes c ON c.id = e.class_id
            WHERE e.status = N'studying' AND c.name = @ClassName AND c.section = @Section
            ORDER BY e.roll_no, s.admission_no;
            """, connection))
        {
            command.Parameters.AddWithValue("@ClassName", className);
            command.Parameters.AddWithValue("@Section", section);
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                students.Add(new AttendanceStudentRow
                {
                    RollNo = reader.GetString(0),
                    Name = reader.GetString(1),
                    Status = "Present"
                });
            }
        }

        return new AttendanceMarkViewModel
        {
            ClassName = className,
            Section = section,
            Date = DateTime.Today.ToString("dd MMM yyyy"),
            Students = students
        };
    }

    public static async Task<MarksEntryViewModel> EnterMarksAsync(DbConnectionFactory db)
    {
        var model = new MarksEntryViewModel
        {
            Exam = "No exam selected",
            ClassName = "-",
            Subject = "-",
            Students = []
        };

        await using var connection = db.Create();
        await connection.OpenAsync();
        await using (var command = new SqlCommand("""
            SELECT TOP (1) e.name, c.name + N'-' + c.section, s.name, es.total_marks, es.id, c.id
            FROM dbo.exam_subjects es
            INNER JOIN dbo.exams e ON e.id = es.exam_id
            INNER JOIN dbo.subjects s ON s.id = es.subject_id
            INNER JOIN dbo.classes c ON c.id = s.class_id
            ORDER BY es.id;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            if (await reader.ReadAsync())
            {
                model.Exam = reader.GetString(0);
                model.ClassName = reader.GetString(1);
                model.Subject = reader.GetString(2);
                var maxMarks = Convert.ToInt32(reader.GetDecimal(3));
                var classId = reader.GetInt32(5);
                reader.Close();

                await using var students = new SqlCommand("""
                    SELECT ISNULL(e.roll_no, s.admission_no), LTRIM(RTRIM(ISNULL(s.first_name,N'') + N' ' + ISNULL(s.last_name,N'')))
                    FROM dbo.enrollments e
                    INNER JOIN dbo.students s ON s.id = e.student_id
                    WHERE e.class_id = @ClassId AND e.status = N'studying'
                    ORDER BY e.roll_no, s.admission_no;
                    """, connection);
                students.Parameters.AddWithValue("@ClassId", classId);
                await using var studentReader = await students.ExecuteReaderAsync();
                while (await studentReader.ReadAsync())
                {
                    model.Students.Add(new MarksStudentRow
                    {
                        RollNo = studentReader.GetString(0),
                        Name = studentReader.GetString(1),
                        MaxMarks = maxMarks,
                        Obtained = 0
                    });
                }
            }
        }

        return model;
    }

    public static async Task<AttendanceSummaryViewModel> AttendanceSummaryAsync(DbConnectionFactory db)
    {
        var model = new AttendanceSummaryViewModel { Percentage = "0%", Months = [] };
        await using var connection = db.Create();
        await connection.OpenAsync();
        await using (var command = new SqlCommand("""
            SELECT
                SUM(CASE WHEN status = N'present' THEN 1 ELSE 0 END),
                SUM(CASE WHEN status = N'absent' THEN 1 ELSE 0 END),
                SUM(CASE WHEN status = N'late' THEN 1 ELSE 0 END),
                SUM(CASE WHEN status = N'leave' THEN 1 ELSE 0 END),
                COUNT(*)
            FROM dbo.attendance;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            if (await reader.ReadAsync() && !reader.IsDBNull(4))
            {
                model.Present = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                model.Absent = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                model.Late = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                model.Leave = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);
                var total = reader.GetInt32(4);
                model.Percentage = total == 0 ? "0%" : Math.Round((model.Present + model.Late) * 100m / total) + "%";
            }
        }

        await using (var command = new SqlCommand("""
            SELECT YEAR(attendance_date), MONTH(attendance_date), COUNT(*), SUM(CASE WHEN status IN (N'present', N'late') THEN 1 ELSE 0 END)
            FROM dbo.attendance
            GROUP BY YEAR(attendance_date), MONTH(attendance_date)
            ORDER BY YEAR(attendance_date), MONTH(attendance_date);
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                var working = reader.GetInt32(2);
                var present = reader.GetInt32(3);
                model.Months.Add(new AttendanceMonthRow
                {
                    Month = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(reader.GetInt32(1)) + " " + reader.GetInt32(0),
                    WorkingDays = working,
                    Present = present,
                    Percentage = working == 0 ? "0%" : Math.Round(present * 100m / working) + "%"
                });
            }
        }

        return model;
    }

    public static async Task<ProgressReportViewModel> ProgressReportAsync(DbConnectionFactory db)
    {
        var model = new ProgressReportViewModel
        {
            StudentName = "-",
            ClassName = "-",
            Session = "-",
            RollNo = "-",
            OverallGrade = "-",
            Percentage = "0%",
            Remarks = "No EMS result records are available yet.",
            Subjects = []
        };

        await using var connection = db.Create();
        await connection.OpenAsync();
        await using (var command = new SqlCommand("""
            SELECT TOP (1) LTRIM(RTRIM(ISNULL(s.first_name,N'') + N' ' + ISNULL(s.last_name,N''))),
                   ISNULL(c.name + N'-' + c.section, N'-'), ISNULL(y.name, N'-'), ISNULL(e.roll_no, s.admission_no)
            FROM dbo.students s
            LEFT JOIN dbo.enrollments e ON e.student_id = s.id AND e.status = N'studying'
            LEFT JOIN dbo.classes c ON c.id = e.class_id
            LEFT JOIN dbo.academic_years y ON y.id = c.academic_year_id
            ORDER BY s.id;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            if (await reader.ReadAsync())
            {
                model.StudentName = reader.GetString(0);
                model.ClassName = reader.GetString(1);
                model.Session = reader.GetString(2);
                model.RollNo = reader.GetString(3);
            }
        }

        decimal obtainedTotal = 0;
        decimal maxTotal = 0;
        await using (var command = new SqlCommand("""
            SELECT s.name, es.total_marks, r.obtained_marks, r.is_absent
            FROM dbo.results r
            INNER JOIN dbo.exam_subjects es ON es.id = r.exam_subject_id
            INNER JOIN dbo.subjects s ON s.id = es.subject_id
            ORDER BY s.name;
            """, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                var total = Convert.ToInt32(reader.GetDecimal(1));
                var obtained = reader.IsDBNull(2) || reader.GetBoolean(3) ? 0 : Convert.ToInt32(reader.GetDecimal(2));
                obtainedTotal += obtained;
                maxTotal += total;
                model.Subjects.Add(new ProgressSubjectRow
                {
                    Subject = reader.GetString(0),
                    Total = total,
                    Obtained = obtained,
                    Grade = total == 0 ? "-" : Grade(obtained * 100m / total)
                });
            }
        }

        if (maxTotal > 0)
        {
            var percent = obtainedTotal * 100m / maxTotal;
            model.Percentage = percent.ToString("0.0") + "%";
            model.OverallGrade = Grade(percent);
            model.Remarks = "Progress calculated from EMS examination results.";
        }

        return model;
    }

    public static async Task<ProfileViewModel> ProfileAsync(DbConnectionFactory db, string role)
    {
        var profile = new ProfileViewModel
        {
            Role = role,
            FullName = "No EMS profile",
            Username = "-",
            Email = "-",
            Phone = "-",
            DepartmentOrClass = "-",
            Identifier = "-",
            Address = "-"
        };

        await using var connection = db.Create();
        await connection.OpenAsync();
        if (role.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
        {
            await using var command = new SqlCommand("""
                SELECT TOP (1) s.full_name, ISNULL(u.username, N'-'), ISNULL(u.email, N'-'), ISNULL(s.phone, N'-'), s.designation, s.employee_no, ISNULL(s.address, N'-')
                FROM dbo.staff s
                LEFT JOIN dbo.users u ON u.id = s.user_id
                ORDER BY s.id;
                """, connection);
            await using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                profile.FullName = reader.GetString(0);
                profile.Username = reader.GetString(1);
                profile.Email = reader.GetString(2);
                profile.Phone = reader.GetString(3);
                profile.DepartmentOrClass = reader.GetString(4);
                profile.Identifier = reader.GetString(5);
                profile.Address = reader.GetString(6);
            }
        }
        else if (role.Equals("Student", StringComparison.OrdinalIgnoreCase))
        {
            await using var command = new SqlCommand("""
                SELECT TOP (1) LTRIM(RTRIM(ISNULL(s.first_name,N'') + N' ' + ISNULL(s.last_name,N''))), ISNULL(u.username, N'-'), ISNULL(s.email, N'-'), ISNULL(s.phone, N'-'),
                       ISNULL(c.name + N'-' + c.section, N'-'), s.admission_no, ISNULL(s.current_address, N'-')
                FROM dbo.students s
                LEFT JOIN dbo.users u ON u.id = s.user_id
                LEFT JOIN dbo.enrollments e ON e.student_id = s.id AND e.status = N'studying'
                LEFT JOIN dbo.classes c ON c.id = e.class_id
                ORDER BY s.id;
                """, connection);
            await using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                profile.FullName = reader.GetString(0);
                profile.Username = reader.GetString(1);
                profile.Email = reader.GetString(2);
                profile.Phone = reader.GetString(3);
                profile.DepartmentOrClass = reader.GetString(4);
                profile.Identifier = reader.GetString(5);
                profile.Address = reader.GetString(6);
            }
        }
        else
        {
            await using var command = new SqlCommand("""
                SELECT TOP (1) username, ISNULL(email, N'-'), role
                FROM dbo.users
                ORDER BY id;
                """, connection);
            await using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                profile.FullName = reader.GetString(0);
                profile.Username = reader.GetString(0);
                profile.Email = reader.GetString(1);
                profile.DepartmentOrClass = reader.GetString(2);
                profile.Identifier = reader.GetString(2);
            }
        }

        return profile;
    }

    private static async Task<ModulePageViewModel> ModulesPageAsync(DbConnectionFactory db, string key, string title, string subtitle, string dash, string group) =>
        await PageAsync(db, key, title, subtitle, "bi-grid", group, dash,
            ["Code", "Name", "Core", "Status"],
            "SELECT id, code, name, CASE WHEN is_core = 1 THEN N'Yes' ELSE N'No' END, N'Active' FROM dbo.modules ORDER BY id;");

    private static async Task<ModulePageViewModel> PageAsync(
        DbConnectionFactory db,
        string key,
        string title,
        string subtitle,
        string icon,
        string group,
        string dashboardUrl,
        string[] columns,
        string sql,
        bool resultMode = false,
        bool studentResultMode = false)
    {
        var rows = new List<ModuleRow>();
        await using var connection = db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var id = Convert.ToInt32(reader.GetValue(0), CultureInfo.InvariantCulture);
            string[] cells;
            if (resultMode)
            {
                var absent = reader.GetBoolean(6);
                var obtained = reader.IsDBNull(4) ? 0 : reader.GetDecimal(4);
                var total = reader.GetDecimal(5);
                cells =
                [
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    absent ? "Absent" : obtained.ToString("0.##") + "/" + total.ToString("0.##"),
                    absent || total == 0 ? "-" : Grade(obtained * 100m / total),
                    absent ? "Absent" : obtained >= total * 0.4m ? "Pass" : "Fail"
                ];
            }
            else if (studentResultMode)
            {
                var absent = reader.GetBoolean(5);
                var obtained = reader.IsDBNull(3) ? 0 : reader.GetDecimal(3);
                var total = reader.GetDecimal(4);
                cells =
                [
                    reader.GetString(1),
                    reader.GetString(2),
                    absent ? "Absent" : obtained.ToString("0.##") + "/" + total.ToString("0.##"),
                    absent || total == 0 ? "-" : Grade(obtained * 100m / total),
                    absent ? "Absent" : obtained >= total * 0.4m ? "Pass" : "Fail"
                ];
            }
            else
            {
                cells = new string[columns.Length];
                for (var i = 0; i < columns.Length; i++)
                {
                    cells[i] = Format(reader.IsDBNull(i + 1) ? null : reader.GetValue(i + 1));
                }
            }

            var values = new Dictionary<string, string>();
            for (var i = 0; i < columns.Length; i++)
            {
                values[columns[i]] = cells[i];
            }

            rows.Add(Row(id, values, cells));
        }

        return Page(key, title, subtitle, icon, group, dashboardUrl, columns, rows,
            columns.Select(c => Field(c, c)).ToArray(),
            showAdd: false, allowEdit: false, allowDelete: false);
    }

    private static string Format(object? value) => value switch
    {
        null or DBNull => "-",
        DateTime date => date.ToString("dd MMM yyyy"),
        decimal number => number.ToString("0.##"),
        bool flag => flag ? "Yes" : "No",
        _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "-"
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
