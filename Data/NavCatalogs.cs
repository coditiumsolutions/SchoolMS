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
        new("School", "Institution Setup", "/Admin/Institutions", "bi-building",
        [
            new("Institutions", "Institutions", "/Admin/Institutions", "bi-bank"),
            new("InstitutionTypes", "Institution Types", "/Admin/InstitutionTypes", "bi-tags"),
            new("Campuses", "Campuses", "/Admin/Campuses", "bi-diagram-3"),
            new("Departments", "Departments", "/Admin/Departments", "bi-diagram-2"),
            new("Programs", "Programs", "/Admin/Programs", "bi-mortarboard"),
            new("ProgramLevels", "Program Levels", "/Admin/ProgramLevels", "bi-bar-chart-steps"),
            new("Courses", "Courses", "/Admin/Courses", "bi-book"),
            new("ProgramCourses", "Program Courses", "/Admin/ProgramCourses", "bi-journal-bookmark"),
            new("AcademicSessions", "Academic Sessions", "/Admin/AcademicSessions", "bi-calendar3"),
            new("Terms", "Terms", "/Admin/Terms", "bi-calendar2-range"),
            new("Sections", "Sections", "/Admin/Sections", "bi-grid-3x3-gap"),
            new("Rooms", "Rooms", "/Admin/Rooms", "bi-door-open")
        ]),
        new("Staff", "User & Staff", "/Admin/Users", "bi-people",
        [
            new("Persons", "Persons", "/Admin/Persons", "bi-person-vcard"),
            new("Users", "Users", "/Admin/Users", "bi-person-gear"),
            new("Roles", "Roles", "/Admin/Roles", "bi-shield-lock"),
            new("Permissions", "Permissions", "/Admin/Permissions", "bi-key"),
            new("RolePermissions", "Role Permissions", "/Admin/RolePermissions", "bi-shield-check"),
            new("UserRoles", "User Roles", "/Admin/UserRoles", "bi-person-check"),
            new("Staff", "Staff", "/Admin/Staff", "bi-person-badge"),
            new("Payroll", "Payroll", "/Admin/Payroll", "bi-cash")
        ]),
        new("Students", "Student Management", "/Admin/Students", "bi-mortarboard",
        [
            new("Students", "Students", "/Admin/Students", "bi-person"),
            new("Admissions", "Admissions", "/Admin/Admissions", "bi-person-plus"),
            new("Enrollments", "Enrollments", "/Admin/Enrollments", "bi-journal-check"),
            new("Guardians", "Guardians", "/Admin/Guardians", "bi-people"),
            new("StudentGuardians", "Student Guardians", "/Admin/StudentGuardians", "bi-link-45deg"),
            new("StudentCourses", "Student Courses", "/Admin/StudentCourses", "bi-journal")
        ]),
        new("Fees", "Fee Management", "/Admin/FeeTypes", "bi-cash-stack",
        [
            new("FeeTypes", "Fee Types", "/Admin/FeeTypes", "bi-tags"),
            new("FeeStructures", "Fee Structures", "/Admin/FeeStructures", "bi-cash-coin"),
            new("FeeInvoices", "Fee Invoices", "/Admin/FeeInvoices", "bi-file-earmark-text"),
            new("FeeInvoiceItems", "Fee Invoice Items", "/Admin/FeeInvoiceItems", "bi-receipt"),
            new("Payments", "Payments", "/Admin/Payments", "bi-credit-card")
        ]),
        new("Attendance", "Attendance", "/Admin/StudentAttendance", "bi-calendar-check",
        [
            new("StudentAttendance", "Student Attendance", "/Admin/StudentAttendance", "bi-calendar2-week"),
            new("StaffAttendance", "Staff Attendance", "/Admin/StaffAttendance", "bi-person-check"),
            new("LeaveRequests", "Leave Requests", "/Admin/LeaveRequests", "bi-calendar-minus")
        ]),
        new("Exams", "Examination", "/Admin/Exams", "bi-journal-text",
        [
            new("GradingScales", "Grading Scales", "/Admin/GradingScales", "bi-award"),
            new("GradingScaleDetails", "Grading Scale Details", "/Admin/GradingScaleDetails", "bi-list-ol"),
            new("Exams", "Exams", "/Admin/Exams", "bi-journal"),
            new("ExamSchedules", "Exam Schedules", "/Admin/ExamSchedules", "bi-calendar-event"),
            new("ExamResults", "Exam Results", "/Admin/ExamResults", "bi-clipboard-data")
        ]),
        new("Timetable", "Academics", "/Admin/CourseOfferings", "bi-table",
        [
            new("CourseOfferings", "Course Offerings", "/Admin/CourseOfferings", "bi-easel"),
            new("ClassSchedules", "Class Schedules", "/Admin/ClassSchedules", "bi-clock"),
            new("Assignments", "Assignments", "/Admin/Assignments", "bi-journal-plus"),
            new("AssignmentSubmissions", "Assignment Submissions", "/Admin/AssignmentSubmissions", "bi-upload")
        ]),
        new("Other", "Campus Services", "/Admin/Notices", "bi-grid",
        [
            new("Notices", "Notices", "/Admin/Notices", "bi-megaphone"),
            new("Books", "Books", "/Admin/Books", "bi-bookshelf"),
            new("BookCopies", "Book Copies", "/Admin/BookCopies", "bi-upc"),
            new("BookLoans", "Book Loans", "/Admin/BookLoans", "bi-journal-arrow-up"),
            new("Hostels", "Hostels", "/Admin/Hostels", "bi-house"),
            new("HostelAllocations", "Hostel Allocations", "/Admin/HostelAllocations", "bi-door-closed"),
            new("Vehicles", "Vehicles", "/Admin/Vehicles", "bi-truck"),
            new("TransportRoutes", "Transport Routes", "/Admin/TransportRoutes", "bi-bus-front"),
            new("StudentTransport", "Student Transport", "/Admin/StudentTransport", "bi-signpost"),
            new("AuditLogs", "Audit Logs", "/Admin/AuditLogs", "bi-clipboard-data")
        ]),
        new("System", "System", "/Admin/Profile", "bi-gear",
        [
            new("Profile", "My Profile", "/Admin/Profile", "bi-person-circle"),
            new("ChangePassword", "Change Password", "/Admin/ChangePassword", "bi-key")
        ])
    ];

    public static readonly NavMain[] Main =
    [
        new("Dashboard", "Dashboard", "/Admin/Dashboard", [Section("Dashboard")]),
        new("School", "Institution Setup", "/Admin/Institutions", [Section("School")]),
        new("Students", "Student Management", "/Admin/Students", [Section("Students")]),
        new("Fees", "Fee Management", "/Admin/FeeTypes", [Section("Fees")]),
        new("Modules", "Modules", "/Admin/Users",
        [
            Section("Staff"),
            Section("Attendance"),
            Section("Exams"),
            Section("Timetable"),
            Section("Other"),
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
