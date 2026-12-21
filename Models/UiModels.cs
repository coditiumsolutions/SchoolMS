namespace SchoolMS.Models;

public class BreadcrumbItem
{
    public string Text { get; set; } = string.Empty;
    public string? Url { get; set; }
}

public class FilterField
{
    public string Name { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public List<string> Options { get; set; } = [];
}

public class FormField
{
    public string Name { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Type { get; set; } = "text";
    public List<string> Options { get; set; } = [];
    public bool Required { get; set; } = true;
}

public class ModuleRow
{
    public string Id { get; set; } = string.Empty;
    public List<string> Cells { get; set; } = [];
    public Dictionary<string, string> Values { get; set; } = [];
}

public class ModulePageViewModel
{
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Icon { get; set; } = "bi-grid";
    public string SearchPlaceholder { get; set; } = "Search records...";
    public bool ShowAddButton { get; set; } = true;
    public string AddButtonText { get; set; } = "Add New";
    public bool ShowActions { get; set; } = true;
    public bool AllowEdit { get; set; } = true;
    public bool AllowDelete { get; set; } = true;
    public List<BreadcrumbItem> Breadcrumbs { get; set; } = [];
    public List<FilterField> Filters { get; set; } = [];
    public List<string> Columns { get; set; } = [];
    public List<ModuleRow> Rows { get; set; } = [];
    public List<FormField> FormFields { get; set; } = [];
}

public class StatCard
{
    public string Label { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Hint { get; set; } = string.Empty;
    public string Icon { get; set; } = "bi-graph-up";
    public string Tone { get; set; } = "navy";
}

public class DashboardTable
{
    public string Title { get; set; } = string.Empty;
    public string? LinkText { get; set; }
    public string? LinkUrl { get; set; }
    public List<string> Columns { get; set; } = [];
    public List<List<string>> Rows { get; set; } = [];
}

public class AdminDashboardViewModel
{
    public List<StatCard> Stats { get; set; } = [];
    public DashboardTable RecentAdmissions { get; set; } = new();
    public DashboardTable RecentPayments { get; set; } = new();
    public string FeeChartJson { get; set; } = "[]";
    public string AttendanceChartJson { get; set; } = "[]";
    public string EnrollmentChartJson { get; set; } = "[]";
}

public class TeacherDashboardViewModel
{
    public List<StatCard> Stats { get; set; } = [];
    public DashboardTable TodaySchedule { get; set; } = new();
    public DashboardTable RecentAttendance { get; set; } = new();
    public DashboardTable UpcomingExams { get; set; } = new();
    public DashboardTable Announcements { get; set; } = new();
}

public class StudentDashboardViewModel
{
    public List<StatCard> Stats { get; set; } = [];
    public DashboardTable WeeklyTimetable { get; set; } = new();
    public DashboardTable RecentAttendance { get; set; } = new();
    public DashboardTable LatestResults { get; set; } = new();
    public DashboardTable Announcements { get; set; } = new();
    public int PaidPercent { get; set; }
    public string TotalFee { get; set; } = string.Empty;
    public string PaidFee { get; set; } = string.Empty;
    public string OutstandingFee { get; set; } = string.Empty;
}

public class ProfileViewModel
{
    public string Role { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string DepartmentOrClass { get; set; } = string.Empty;
    public string Identifier { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

public class AttendanceMarkViewModel
{
    public string ClassName { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public List<AttendanceStudentRow> Students { get; set; } = [];
}

public class AttendanceStudentRow
{
    public string RollNo { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Present";
}

public class MarksEntryViewModel
{
    public string Exam { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public List<MarksStudentRow> Students { get; set; } = [];
}

public class MarksStudentRow
{
    public string RollNo { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int MaxMarks { get; set; } = 100;
    public int Obtained { get; set; }
}

public class TimetableGridViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public List<string> Days { get; set; } = [];
    public List<TimetableGridRow> Rows { get; set; } = [];
}

public class TimetableGridRow
{
    public string Period { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public List<string> Cells { get; set; } = [];
}

public class ProgressReportViewModel
{
    public string StudentName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string Session { get; set; } = string.Empty;
    public string RollNo { get; set; } = string.Empty;
    public List<ProgressSubjectRow> Subjects { get; set; } = [];
    public string OverallGrade { get; set; } = string.Empty;
    public string Percentage { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;
}

public class ProgressSubjectRow
{
    public string Subject { get; set; } = string.Empty;
    public int Total { get; set; }
    public int Obtained { get; set; }
    public string Grade { get; set; } = string.Empty;
}

public class AttendanceSummaryViewModel
{
    public int Present { get; set; }
    public int Absent { get; set; }
    public int Late { get; set; }
    public int Leave { get; set; }
    public string Percentage { get; set; } = string.Empty;
    public List<AttendanceMonthRow> Months { get; set; } = [];
}

public class AttendanceMonthRow
{
    public string Month { get; set; } = string.Empty;
    public int WorkingDays { get; set; }
    public int Present { get; set; }
    public string Percentage { get; set; } = string.Empty;
}
