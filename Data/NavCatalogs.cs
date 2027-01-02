namespace SchoolMS.Data;

public sealed record NavLink(string Key, string Text, string Url, string Icon);

public sealed record NavSection(string Key, string Text, string Url, string Icon, NavLink[] Links)
{
    public bool Contains(string? active) =>
        !string.IsNullOrWhiteSpace(active) &&
        (Key.Equals(active, StringComparison.OrdinalIgnoreCase) ||
         Links.Any(link => link.Key.Equals(active, StringComparison.OrdinalIgnoreCase)));
}

public sealed record NavMain(string Key, string Text, string Url, NavSection[] Sections)
{
    public bool Contains(string? active) =>
        !string.IsNullOrWhiteSpace(active) &&
        (Key.Equals(active, StringComparison.OrdinalIgnoreCase) ||
         Sections.Any(section => section.Contains(active)));
}

public static class AdminNavCatalog
{
    public static readonly NavSection[] Sections =
    [
        new("Dashboard", "Dashboard", "/Admin/Dashboard", "bi-speedometer2",
        [
            new("Dashboard", "Dashboard Overview", "/Admin/Dashboard", "bi-speedometer2")
        ]),
        new("School", "Institution Setup", "/Admin/institutes", "bi-building",
        [
            new("institutes", "Institutes", "/Admin/institutes", "bi-bank"),
            new("campuses", "Campuses", "/Admin/campuses", "bi-diagram-3"),
            new("modules", "Modules", "/Admin/modules", "bi-grid"),
            new("campus_modules", "Campus Modules", "/Admin/campus_modules", "bi-ui-checks"),
            new("academic_years", "Academic Years", "/Admin/academic_years", "bi-calendar3"),
            new("classes", "Classes", "/Admin/classes", "bi-easel")
        ]),
        new("Staff", "User & Staff", "/Admin/users", "bi-people",
        [
            new("users", "Users", "/Admin/users", "bi-person-gear"),
            new("user_modules", "User Modules", "/Admin/user_modules", "bi-person-check"),
            new("staff", "Staff", "/Admin/staff", "bi-person-badge")
        ]),
        new("Students", "Student Management", "/Admin/students", "bi-mortarboard",
        [
            new("students", "All Students", "/Admin/students", "bi-person"),
            new("inactive_students", "Inactive Students", "/Admin/students/Inactive", "bi-person-dash"),
            new("add_student", "Add Student", "/Admin/students/Create", "bi-person-plus"),
            new("enrollments", "Enrollments", "/Admin/enrollments", "bi-journal-check")
        ]),
        new("Fees", "Fee Management", "/Admin/fees", "bi-cash-stack",
        [
            new("fees", "Fees", "/Admin/fees", "bi-cash-coin"),
            new("payments", "Payments", "/Admin/payments", "bi-credit-card")
        ]),
        new("Attendance", "Attendance", "/Admin/attendance", "bi-calendar-check",
        [
            new("attendance", "Attendance", "/Admin/attendance", "bi-calendar2-week")
        ]),
        new("Exams", "Examination", "/Admin/exams", "bi-journal-text",
        [
            new("exams", "Exams", "/Admin/exams", "bi-journal"),
            new("exam_subjects", "Exam Subjects", "/Admin/exam_subjects", "bi-journal-bookmark"),
            new("results", "Results", "/Admin/results", "bi-clipboard-data")
        ]),
        new("Timetable", "Academics", "/Admin/subjects", "bi-table",
        [
            new("subjects", "Subjects", "/Admin/subjects", "bi-book"),
            new("timetable", "Timetable", "/Admin/timetable", "bi-calendar-week")
        ]),
        new("System", "System", "/Admin/Profile", "bi-gear",
        [
            new("Profile", "My Profile", "/Admin/Profile", "bi-person-circle"),
            new("SchoolSetup", "School Setup", "/Admin/SchoolSetup", "bi-building-gear"),
            new("ChangePassword", "Change Password", "/Admin/ChangePassword", "bi-key")
        ])
    ];

    public static readonly NavMain[] Main =
    [
        new("Dashboard", "Dashboard", "/Admin/Dashboard", [Section("Dashboard")]),
        new("Students", "Student Management", "/Admin/students", [Section("Students")]),
        new("Fees", "Fee Management", "/Admin/fees", [Section("Fees")]),
        new("Modules", "Modules", "/Admin/institutes",
        [
            Section("School"),
            Section("Staff"),
            Section("Attendance"),
            Section("Exams"),
            Section("Timetable"),
            Section("System")
        ])
    ];

    private static NavSection Section(string key) =>
        Sections.First(section => section.Key.Equals(key, StringComparison.OrdinalIgnoreCase));

    public static NavSection Current(string? active) =>
        Sections.FirstOrDefault(section => section.Contains(active)) ?? Sections[0];

    public static NavMain CurrentMain(string? active) =>
        Main.FirstOrDefault(item => item.Contains(active)) ?? Main[0];
}

public static class TeacherNavCatalog
{
    public static readonly NavSection[] Sections =
    [
        new("Dashboard", "Dashboard", "/Teacher/Dashboard", "bi-speedometer2",
        [
            new("Dashboard", "Dashboard Overview", "/Teacher/Dashboard", "bi-speedometer2")
        ]),
        new("Classes", "My Classes", "/Teacher/MyClasses", "bi-easel",
        [
            new("MyClasses", "My Classes", "/Teacher/MyClasses", "bi-journal"),
            new("MyStudents", "My Students", "/Teacher/MyStudents", "bi-people"),
            new("ClassTimetable", "Class Timetable", "/Teacher/ClassTimetable", "bi-calendar-week"),
            new("Subjects", "Subjects", "/Teacher/Subjects", "bi-book")
        ]),
        new("Attendance", "Attendance", "/Teacher/MarkAttendance", "bi-calendar-check",
        [
            new("MarkAttendance", "Mark Student Attendance", "/Teacher/MarkAttendance", "bi-clipboard-check"),
            new("AttendanceHistory", "Attendance History", "/Teacher/AttendanceHistory", "bi-clock-history")
        ]),
        new("Exams", "Examinations", "/Teacher/ExamSchedule", "bi-journal-text",
        [
            new("ExamSchedule", "Exam Schedule", "/Teacher/ExamSchedule", "bi-calendar-event"),
            new("EnterMarks", "Enter Student Marks", "/Teacher/EnterMarks", "bi-pencil-square"),
            new("StudentResults", "Student Results", "/Teacher/StudentResults", "bi-clipboard-data")
        ]),
        new("Communication", "Communication", "/Teacher/Announcements", "bi-chat-dots",
        [
            new("Announcements", "Announcements", "/Teacher/Announcements", "bi-megaphone"),
            new("Notifications", "Notifications", "/Teacher/Notifications", "bi-bell")
        ]),
        new("System", "Account", "/Teacher/Profile", "bi-person-circle",
        [
            new("Profile", "My Profile", "/Teacher/Profile", "bi-person-circle"),
            new("ChangePassword", "Change Password", "/Teacher/ChangePassword", "bi-key")
        ])
    ];

    public static NavSection Current(string? active) =>
        Sections.FirstOrDefault(section => section.Contains(active)) ?? Sections[0];
}

public static class StudentNavCatalog
{
    public static readonly NavSection[] Sections =
    [
        new("Dashboard", "Dashboard", "/Student/Dashboard", "bi-speedometer2",
        [
            new("Dashboard", "Dashboard Overview", "/Student/Dashboard", "bi-speedometer2")
        ]),
        new("Academic", "My Academics", "/Student/MyClass", "bi-mortarboard",
        [
            new("Profile", "My Profile", "/Student/Profile", "bi-person"),
            new("MyClass", "My Class", "/Student/MyClass", "bi-easel"),
            new("MySubjects", "My Subjects", "/Student/MySubjects", "bi-book"),
            new("MyTimetable", "My Timetable", "/Student/MyTimetable", "bi-calendar-week")
        ]),
        new("Attendance", "Attendance", "/Student/MyAttendance", "bi-calendar-check",
        [
            new("MyAttendance", "My Attendance", "/Student/MyAttendance", "bi-calendar2-week"),
            new("AttendanceSummary", "Attendance Summary", "/Student/AttendanceSummary", "bi-bar-chart")
        ]),
        new("Fees", "Fees", "/Student/FeeVouchers", "bi-wallet2",
        [
            new("FeeVouchers", "My Fee Vouchers", "/Student/FeeVouchers", "bi-file-earmark-text"),
            new("PaymentHistory", "Payment History", "/Student/PaymentHistory", "bi-credit-card"),
            new("OutstandingFees", "Outstanding Fees", "/Student/OutstandingFees", "bi-exclamation-circle")
        ]),
        new("Exams", "Examinations", "/Student/ExamSchedule", "bi-journal-text",
        [
            new("ExamSchedule", "Exam Schedule", "/Student/ExamSchedule", "bi-calendar-event"),
            new("MyResults", "My Results", "/Student/MyResults", "bi-clipboard-data"),
            new("ProgressReport", "Progress Report", "/Student/ProgressReport", "bi-graph-up")
        ]),
        new("Communication", "Communication", "/Student/Announcements", "bi-chat-dots",
        [
            new("Announcements", "Announcements", "/Student/Announcements", "bi-megaphone"),
            new("Notifications", "Notifications", "/Student/Notifications", "bi-bell")
        ]),
        new("System", "Account", "/Student/ChangePassword", "bi-key",
        [
            new("ChangePassword", "Change Password", "/Student/ChangePassword", "bi-key")
        ])
    ];

    public static NavSection Current(string? active) =>
        Sections.FirstOrDefault(section => section.Contains(active)) ?? Sections[0];
}
