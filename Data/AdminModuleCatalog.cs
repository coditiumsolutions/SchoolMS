using SchoolMS.Models;
using static SchoolMS.Data.ModuleFactory;

namespace SchoolMS.Data;

public static class AdminModuleCatalog
{
    private const string Dash = "/Admin/Dashboard";

    public static ModulePageViewModel? Get(string key) => key switch
    {
        "Schools" => Page("Schools", "Schools", "Manage registered school profiles and contact details.", "bi-building", "School Management", Dash,
            ["School", "Code", "City", "Phone", "Email", "Status"],
            SampleData.Schools.Select(s => Row(s.Id, Dict(("Name", s.Name), ("Code", s.Code), ("City", s.City), ("Phone", s.Phone), ("Email", s.Email), ("Status", s.Status)), s.Name, s.Code, s.City, s.Phone, s.Email, s.Status)),
            [Field("Name", "School Name"), Field("Code", "Code"), Field("City", "City"), Field("Phone", "Phone"), Field("Email", "Email", "email"), Field("Status", "Status", "select", true, "Active", "Inactive")],
            [Filter("Status", "Status", "Active", "Inactive")]),

        "Branches" => Page("Branches", "Branches", "Manage campus branches and campus heads.", "bi-diagram-3", "School Management", Dash,
            ["Branch", "School", "Address", "Head", "Phone", "Status"],
            SampleData.Branches.Select(b => Row(b.Id, Dict(("Name", b.Name), ("School", b.School), ("Address", b.Address), ("Head", b.Head), ("Phone", b.Phone), ("Status", b.Status)), b.Name, b.School, b.Address, b.Head, b.Phone, b.Status)),
            [Field("Name", "Branch Name"), Field("School", "School", "select", true, "CIS", "CJC"), Field("Address", "Address"), Field("Head", "Campus Head"), Field("Phone", "Phone"), Field("Status", "Status", "select", true, "Active", "Inactive")],
            [Filter("School", "School", "CIS", "CJC"), Filter("Status", "Status", "Active", "Inactive")]),

        "AcademicSessions" => Page("AcademicSessions", "Academic Sessions", "Define academic years used across admissions, fees and exams.", "bi-calendar3", "School Management", Dash,
            ["Session", "Start Date", "End Date", "Status"],
            SampleData.AcademicSessions.Select(s => Row(s.Id, Dict(("Name", s.Name), ("StartDate", s.StartDate), ("EndDate", s.EndDate), ("Status", s.Status)), s.Name, s.StartDate, s.EndDate, s.Status)),
            [Field("Name", "Session Name"), Field("StartDate", "Start Date", "date"), Field("EndDate", "End Date", "date"), Field("Status", "Status", "select", true, "Current", "Closed", "Upcoming")],
            [Filter("Status", "Status", "Current", "Closed")]),

        "Classes" => Page("Classes", "Classes", "Manage grade levels offered in the current session.", "bi-easel", "School Management", Dash,
            ["Class", "Branch", "Session", "Sections", "Students", "Status"],
            SampleData.Classes.Select(c => Row(c.Id, Dict(("Name", c.Name), ("Branch", c.Branch), ("Session", c.Session), ("Sections", c.Sections.ToString()), ("Students", c.Students.ToString()), ("Status", c.Status)), c.Name, c.Branch, c.Session, c.Sections.ToString(), c.Students.ToString(), c.Status)),
            [Field("Name", "Class Name"), Field("Branch", "Branch", "select", true, "Main Campus", "Johar Town Campus", "Junior Campus"), Field("Session", "Session", "select", true, "2026-2027", "2025-2026"), Field("Sections", "Sections", "number"), Field("Students", "Students", "number"), Field("Status", "Status", "select", true, "Active", "Inactive")],
            [Filter("Branch", "Branch", "Main Campus", "Johar Town Campus", "Junior Campus")]),

        "Sections" => Page("Sections", "Sections", "Manage class sections and assigned class teachers.", "bi-grid-3x3-gap", "School Management", Dash,
            ["Section", "Class", "Branch", "Class Teacher", "Students", "Status"],
            SampleData.Sections.Select(s => Row(s.Id, Dict(("Name", s.Name), ("ClassName", s.ClassName), ("Branch", s.Branch), ("ClassTeacher", s.ClassTeacher), ("Students", s.Students.ToString()), ("Status", s.Status)), s.Name, s.ClassName, s.Branch, s.ClassTeacher, s.Students.ToString(), s.Status)),
            [Field("Name", "Section"), Field("ClassName", "Class", "select", true, "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10"), Field("Branch", "Branch", "select", true, "Main Campus", "Junior Campus"), Field("ClassTeacher", "Class Teacher"), Field("Students", "Students", "number"), Field("Status", "Status", "select", true, "Active", "Inactive")],
            [Filter("ClassName", "Class", "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10")]),

        "Subjects" => Page("Subjects", "Subjects", "Manage subjects, codes and assigned teachers.", "bi-book", "School Management", Dash,
            ["Subject", "Code", "Class", "Teacher", "Type", "Status"],
            SampleData.Subjects.Select(s => Row(s.Id, Dict(("Name", s.Name), ("Code", s.Code), ("ClassName", s.ClassName), ("Teacher", s.Teacher), ("Type", s.Type), ("Status", s.Status)), s.Name, s.Code, s.ClassName, s.Teacher, s.Type, s.Status)),
            [Field("Name", "Subject Name"), Field("Code", "Subject Code"), Field("ClassName", "Class", "select", true, "Grade 6", "Grade 8", "Grade 9", "Grade 10"), Field("Teacher", "Teacher"), Field("Type", "Type", "select", true, "Core", "Elective"), Field("Status", "Status", "select", true, "Active", "Inactive")],
            [Filter("ClassName", "Class", "Grade 6", "Grade 8", "Grade 9", "Grade 10"), Filter("Type", "Type", "Core", "Elective")]),

        "Users" => Page("Users", "Users", "Manage application users for admin, staff, teachers and students.", "bi-person-gear", "User & Staff Management", Dash,
            ["Username", "Full Name", "Role", "Email", "Phone", "Status"],
            SampleData.Users.Select(u => Row(u.Id, Dict(("Username", u.Username), ("FullName", u.FullName), ("Role", u.Role), ("Email", u.Email), ("Phone", u.Phone), ("Status", u.Status)), u.Username, u.FullName, u.Role, u.Email, u.Phone, u.Status)),
            [Field("Username", "Username"), Field("FullName", "Full Name"), Field("Role", "Role", "select", true, "Admin", "Teacher", "Student", "Staff"), Field("Email", "Email", "email"), Field("Phone", "Phone"), Field("Status", "Status", "select", true, "Active", "Inactive")],
            [Filter("Role", "Role", "Admin", "Teacher", "Student", "Staff"), Filter("Status", "Status", "Active", "Inactive")]),

        "Roles" => Page("Roles", "Roles", "Define access roles used across the school system.", "bi-shield-lock", "User & Staff Management", Dash,
            ["Role", "Description", "Users", "Status"],
            SampleData.Roles.Select(r => Row(r.Id, Dict(("Name", r.Name), ("Description", r.Description), ("Users", r.Users.ToString()), ("Status", r.Status)), r.Name, r.Description, r.Users.ToString(), r.Status)),
            [Field("Name", "Role Name"), Field("Description", "Description", "textarea"), Field("Users", "Users", "number"), Field("Status", "Status", "select", true, "Active", "Inactive")]),

        "UserRoles" => Page("UserRoles", "User Roles", "Assign roles to users for each campus.", "bi-person-check", "User & Staff Management", Dash,
            ["Username", "Role", "Branch", "Assigned On", "Status"],
            SampleData.UserRoles.Select(r => Row(r.Id, Dict(("Username", r.Username), ("Role", r.Role), ("Branch", r.Branch), ("AssignedOn", r.AssignedOn), ("Status", r.Status)), r.Username, r.Role, r.Branch, r.AssignedOn, r.Status)),
            [Field("Username", "Username"), Field("Role", "Role", "select", true, "Admin", "Teacher", "Student", "Staff"), Field("Branch", "Branch", "select", true, "Main Campus", "Johar Town Campus", "Junior Campus"), Field("AssignedOn", "Assigned On", "date"), Field("Status", "Status", "select", true, "Active", "Inactive")],
            [Filter("Role", "Role", "Admin", "Teacher", "Student", "Staff")]),

        "Employees" => Page("Employees", "Employees", "Manage teaching and non-teaching staff records.", "bi-person-badge", "User & Staff Management", Dash,
            ["Code", "Name", "Department", "Designation", "Subject / Unit", "Phone", "Status"],
            SampleData.Employees.Select(e => Row(e.Id, Dict(("Code", e.Code), ("Name", e.Name), ("Department", e.Department), ("Designation", e.Designation), ("Subject", e.Subject), ("Phone", e.Phone), ("Status", e.Status)), e.Code, e.Name, e.Department, e.Designation, e.Subject, e.Phone, e.Status)),
            [Field("Code", "Employee Code"), Field("Name", "Full Name"), Field("Department", "Department", "select", true, "Teaching", "Accounts", "Library", "Administration"), Field("Designation", "Designation"), Field("Subject", "Subject / Unit"), Field("Phone", "Phone"), Field("Status", "Status", "select", true, "Active", "Inactive")],
            [Filter("Department", "Department", "Teaching", "Accounts", "Library", "Administration")]),

        "Departments" => Page("Departments", "Departments", "Manage school departments and department heads.", "bi-diagram-2", "User & Staff Management", Dash,
            ["Department", "Code", "Head", "Staff", "Status"],
            SampleData.Departments.Select(d => Row(d.Id, Dict(("Name", d.Name), ("Code", d.Code), ("Head", d.Head), ("Staff", d.Staff.ToString()), ("Status", d.Status)), d.Name, d.Code, d.Head, d.Staff.ToString(), d.Status)),
            [Field("Name", "Department Name"), Field("Code", "Code"), Field("Head", "Department Head"), Field("Staff", "Staff Count", "number"), Field("Status", "Status", "select", true, "Active", "Inactive")]),

        "Designations" => Page("Designations", "Designations", "Manage job titles used in staff records.", "bi-award", "User & Staff Management", Dash,
            ["Designation", "Department", "Description", "Status"],
            SampleData.Designations.Select(d => Row(d.Id, Dict(("Name", d.Name), ("Department", d.Department), ("Description", d.Description), ("Status", d.Status)), d.Name, d.Department, d.Description, d.Status)),
            [Field("Name", "Designation"), Field("Department", "Department", "select", true, "Administration", "Teaching", "Accounts", "Library", "Transport", "Examination"), Field("Description", "Description", "textarea"), Field("Status", "Status", "select", true, "Active", "Inactive")],
            [Filter("Department", "Department", "Administration", "Teaching", "Accounts", "Library")]),

        "Students" => Page("Students", "Students", "Manage enrolled student profiles.", "bi-mortarboard", "Student Management", Dash,
            ["Admission No", "Student", "Class", "Section", "Gender", "Guardian", "Status"],
            SampleData.Students.Select(s => Row(s.Id, Dict(("AdmissionNo", s.AdmissionNo), ("Name", s.Name), ("ClassName", s.ClassName), ("Section", s.Section), ("Gender", s.Gender), ("DateOfBirth", s.DateOfBirth), ("Guardian", s.Guardian), ("Status", s.Status)), s.AdmissionNo, s.Name, s.ClassName, s.Section, s.Gender, s.Guardian, s.Status)),
            [Field("AdmissionNo", "Admission No"), Field("Name", "Student Name"), Field("ClassName", "Class", "select", true, "Grade 5", "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10"), Field("Section", "Section", "select", true, "A", "B"), Field("Gender", "Gender", "select", true, "Male", "Female"), Field("DateOfBirth", "Date of Birth", "date"), Field("Guardian", "Guardian"), Field("Status", "Status", "select", true, "Active", "Inactive")],
            [Filter("ClassName", "Class", "Grade 5", "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10"), Filter("Section", "Section", "A", "B")]),

        "Admissions" => Page("Admissions", "Student Admission", "Review and process new admission applications.", "bi-person-plus", "Student Management", Dash,
            ["Application No", "Applicant", "Class", "Applied On", "Campus", "Status"],
            SampleData.Admissions.Select(a => Row(a.Id, Dict(("ApplicationNo", a.ApplicationNo), ("Applicant", a.Applicant), ("ClassName", a.ClassName), ("AppliedOn", a.AppliedOn), ("Campus", a.Campus), ("Status", a.Status)), a.ApplicationNo, a.Applicant, a.ClassName, a.AppliedOn, a.Campus, a.Status)),
            [Field("ApplicationNo", "Application No"), Field("Applicant", "Applicant Name"), Field("ClassName", "Class", "select", true, "Grade 5", "Grade 6", "Grade 7", "Grade 8", "Grade 9"), Field("AppliedOn", "Applied On", "date"), Field("Campus", "Campus", "select", true, "Main Campus", "Johar Town Campus", "Junior Campus"), Field("Status", "Status", "select", true, "Pending", "In Review", "Approved", "Rejected")],
            [Filter("Status", "Status", "Pending", "In Review", "Approved"), Filter("Campus", "Campus", "Main Campus", "Johar Town Campus", "Junior Campus")],
            addText: "New Admission"),

        "StudentEnrollments" => Page("StudentEnrollments", "Student Enrollment", "Track class enrollments for the current academic session.", "bi-journal-check", "Student Management", Dash,
            ["Admission No", "Student", "Session", "Class", "Section", "Enrolled On", "Status"],
            SampleData.StudentEnrollments.Select(e => Row(e.Id, Dict(("AdmissionNo", e.AdmissionNo), ("Student", e.Student), ("Session", e.Session), ("ClassName", e.ClassName), ("Section", e.Section), ("EnrolledOn", e.EnrolledOn), ("Status", e.Status)), e.AdmissionNo, e.Student, e.Session, e.ClassName, e.Section, e.EnrolledOn, e.Status)),
            [Field("AdmissionNo", "Admission No"), Field("Student", "Student"), Field("Session", "Session", "select", true, "2026-2027"), Field("ClassName", "Class"), Field("Section", "Section", "select", true, "A", "B"), Field("EnrolledOn", "Enrolled On", "date"), Field("Status", "Status", "select", true, "Enrolled", "Transferred", "Withdrawn")],
            [Filter("ClassName", "Class", "Grade 5", "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10")]),

        "Guardians" => Page("Guardians", "Guardians", "Manage parent and guardian contact records.", "bi-people", "Student Management", Dash,
            ["Guardian", "Relation", "Student", "Phone", "Email", "Address"],
            SampleData.Guardians.Select(g => Row(g.Id, Dict(("Name", g.Name), ("Relation", g.Relation), ("Student", g.Student), ("Phone", g.Phone), ("Email", g.Email), ("Address", g.Address)), g.Name, g.Relation, g.Student, g.Phone, g.Email, g.Address)),
            [Field("Name", "Guardian Name"), Field("Relation", "Relation", "select", true, "Father", "Mother", "Guardian"), Field("Student", "Student"), Field("Phone", "Phone"), Field("Email", "Email", "email"), Field("Address", "Address", "textarea")]),

        "StudentGuardians" => Page("StudentGuardians", "Student Guardians", "Link students with their primary and secondary guardians.", "bi-link-45deg", "Student Management", Dash,
            ["Student", "Guardian", "Relation", "Primary", "Phone"],
            SampleData.StudentGuardians.Select(g => Row(g.Id, Dict(("Student", g.Student), ("Guardian", g.Guardian), ("Relation", g.Relation), ("Primary", g.Primary), ("Phone", g.Phone)), g.Student, g.Guardian, g.Relation, g.Primary, g.Phone)),
            [Field("Student", "Student"), Field("Guardian", "Guardian"), Field("Relation", "Relation", "select", true, "Father", "Mother", "Guardian"), Field("Primary", "Primary Contact", "select", true, "Yes", "No"), Field("Phone", "Phone")]),

        "FeeCategories" => Page("FeeCategories", "Fee Categories", "Define fee types used in structures and vouchers.", "bi-tags", "Fee Management", Dash,
            ["Category", "Description", "Frequency", "Status"],
            SampleData.FeeCategories.Select(f => Row(f.Id, Dict(("Name", f.Name), ("Description", f.Description), ("Frequency", f.Frequency), ("Status", f.Status)), f.Name, f.Description, f.Frequency, f.Status)),
            [Field("Name", "Category Name"), Field("Description", "Description", "textarea"), Field("Frequency", "Frequency", "select", true, "Monthly", "Term", "Annual", "One-time"), Field("Status", "Status", "select", true, "Active", "Inactive")]),

        "FeeStructures" => Page("FeeStructures", "Fee Structures", "Set class-wise fee amounts for the academic session.", "bi-cash-coin", "Fee Management", Dash,
            ["Class", "Category", "Session", "Amount (PKR)", "Frequency", "Status"],
            SampleData.FeeStructures.Select(f => Row(f.Id, Dict(("ClassName", f.ClassName), ("Category", f.Category), ("Session", f.Session), ("Amount", f.Amount), ("Frequency", f.Frequency), ("Status", f.Status)), f.ClassName, f.Category, f.Session, f.Amount, f.Frequency, f.Status)),
            [Field("ClassName", "Class"), Field("Category", "Category", "select", true, "Tuition Fee", "Transport Fee", "Examination Fee", "Admission Fee", "Lab Fee"), Field("Session", "Session"), Field("Amount", "Amount", "number"), Field("Frequency", "Frequency", "select", true, "Monthly", "Term", "One-time"), Field("Status", "Status", "select", true, "Active", "Inactive")],
            [Filter("ClassName", "Class", "Grade 6", "Grade 8", "Grade 9", "Grade 10")]),

        "StudentFees" => Page("StudentFees", "Student Fees", "Review assigned fee items for individual students.", "bi-receipt", "Fee Management", Dash,
            ["Student", "Class", "Category", "Period", "Amount (PKR)", "Status"],
            SampleData.StudentFees.Select(f => Row(f.Id, Dict(("Student", f.Student), ("ClassName", f.ClassName), ("Category", f.Category), ("Period", f.Period), ("Amount", f.Amount), ("Status", f.Status)), f.Student, f.ClassName, f.Category, f.Period, f.Amount, f.Status)),
            [Field("Student", "Student"), Field("ClassName", "Class"), Field("Category", "Category"), Field("Period", "Period"), Field("Amount", "Amount", "number"), Field("Status", "Status", "select", true, "Paid", "Pending", "Partial")],
            [Filter("Status", "Status", "Paid", "Pending", "Partial"), Filter("ClassName", "Class", "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10")]),

        "FeeVouchers" => Page("FeeVouchers", "Fee Vouchers", "Generate and track monthly fee vouchers.", "bi-file-earmark-text", "Fee Management", Dash,
            ["Voucher No", "Student", "Period", "Amount (PKR)", "Due Date", "Status"],
            SampleData.FeeVouchers.Select(v => Row(v.Id, Dict(("VoucherNo", v.VoucherNo), ("Student", v.Student), ("Period", v.Period), ("Amount", v.Amount), ("DueDate", v.DueDate), ("Status", v.Status)), v.VoucherNo, v.Student, v.Period, v.Amount, v.DueDate, v.Status)),
            [Field("VoucherNo", "Voucher No"), Field("Student", "Student"), Field("Period", "Period"), Field("Amount", "Amount", "number"), Field("DueDate", "Due Date", "date"), Field("Status", "Status", "select", true, "Paid", "Unpaid", "Partial")],
            [Filter("Status", "Status", "Paid", "Unpaid", "Partial")],
            addText: "Generate Voucher"),

        "FeePayments" => Page("FeePayments", "Fee Payments", "Record and review fee payment receipts.", "bi-credit-card", "Fee Management", Dash,
            ["Receipt No", "Voucher No", "Student", "Amount (PKR)", "Paid On", "Method", "Status"],
            SampleData.FeePayments.Select(p => Row(p.Id, Dict(("ReceiptNo", p.ReceiptNo), ("VoucherNo", p.VoucherNo), ("Student", p.Student), ("Amount", p.Amount), ("PaidOn", p.PaidOn), ("Method", p.Method), ("Status", p.Status)), p.ReceiptNo, p.VoucherNo, p.Student, p.Amount, p.PaidOn, p.Method, p.Status)),
            [Field("ReceiptNo", "Receipt No"), Field("VoucherNo", "Voucher No"), Field("Student", "Student"), Field("Amount", "Amount", "number"), Field("PaidOn", "Paid On", "date"), Field("Method", "Method", "select", true, "Cash", "Bank Transfer", "Online"), Field("Status", "Status", "select", true, "Completed", "Partial")],
            [Filter("Method", "Method", "Cash", "Bank Transfer", "Online")],
            addText: "Record Payment"),

        "StudentAttendance" => Page("StudentAttendance", "Student Attendance", "Review daily student attendance records.", "bi-calendar-check", "Attendance", Dash,
            ["Date", "Student", "Class", "Section", "Status", "Time In"],
            SampleData.StudentAttendance.Select(a => Row(a.Id, Dict(("Date", a.Date), ("Student", a.Student), ("ClassName", a.ClassName), ("Section", a.Section), ("Status", a.Status), ("TimeIn", a.TimeIn)), a.Date, a.Student, a.ClassName, a.Section, a.Status, a.TimeIn)),
            [Field("Date", "Date", "date"), Field("Student", "Student"), Field("ClassName", "Class"), Field("Section", "Section", "select", true, "A", "B"), Field("Status", "Status", "select", true, "Present", "Absent", "Late", "Leave"), Field("TimeIn", "Time In")],
            [Filter("ClassName", "Class", "Grade 7", "Grade 8", "Grade 9", "Grade 10"), Filter("Status", "Status", "Present", "Absent", "Late", "Leave")],
            addText: "Mark Attendance"),

        "StaffAttendance" => Page("StaffAttendance", "Staff Attendance", "Review daily employee attendance records.", "bi-person-check", "Attendance", Dash,
            ["Date", "Employee", "Department", "Status", "Time In"],
            SampleData.StaffAttendance.Select(a => Row(a.Id, Dict(("Date", a.Date), ("Employee", a.Employee), ("Department", a.Department), ("Status", a.Status), ("TimeIn", a.TimeIn)), a.Date, a.Employee, a.Department, a.Status, a.TimeIn)),
            [Field("Date", "Date", "date"), Field("Employee", "Employee"), Field("Department", "Department"), Field("Status", "Status", "select", true, "Present", "Absent", "Late", "Leave"), Field("TimeIn", "Time In")],
            [Filter("Department", "Department", "Teaching", "Accounts", "Library", "Administration"), Filter("Status", "Status", "Present", "Late", "Leave")],
            addText: "Mark Attendance"),

        "Exams" => Page("Exams", "Exams", "Plan examination cycles for each class and session.", "bi-journal-text", "Examination", Dash,
            ["Exam", "Session", "Class", "Start Date", "End Date", "Status"],
            SampleData.Exams.Select(e => Row(e.Id, Dict(("Name", e.Name), ("Session", e.Session), ("ClassName", e.ClassName), ("StartDate", e.StartDate), ("EndDate", e.EndDate), ("Status", e.Status)), e.Name, e.Session, e.ClassName, e.StartDate, e.EndDate, e.Status)),
            [Field("Name", "Exam Name"), Field("Session", "Session"), Field("ClassName", "Class"), Field("StartDate", "Start Date", "date"), Field("EndDate", "End Date", "date"), Field("Status", "Status", "select", true, "Scheduled", "Completed", "Draft")],
            [Filter("Status", "Status", "Scheduled", "Completed")]),

        "ExamSubjects" => Page("ExamSubjects", "Exam Subjects", "Assign subjects, dates and marks to each examination.", "bi-journal-plus", "Examination", Dash,
            ["Exam", "Subject", "Class", "Date", "Time", "Max Marks"],
            SampleData.ExamSubjects.Select(e => Row(e.Id, Dict(("Exam", e.Exam), ("Subject", e.Subject), ("ClassName", e.ClassName), ("Date", e.Date), ("Time", e.Time), ("MaxMarks", e.MaxMarks)), e.Exam, e.Subject, e.ClassName, e.Date, e.Time, e.MaxMarks)),
            [Field("Exam", "Exam"), Field("Subject", "Subject"), Field("ClassName", "Class"), Field("Date", "Date", "date"), Field("Time", "Time"), Field("MaxMarks", "Max Marks", "number")],
            [Filter("Exam", "Exam", "Mid Term Examination", "First Term Examination")]),

        "ExamResults" => Page("ExamResults", "Exam Results", "Review compiled student examination results.", "bi-clipboard-data", "Examination", Dash,
            ["Student", "Exam", "Subject", "Obtained", "Max", "Grade", "Status"],
            SampleData.ExamResults.Select(r => Row(r.Id, Dict(("Student", r.Student), ("Exam", r.Exam), ("Subject", r.Subject), ("Obtained", r.Obtained.ToString()), ("MaxMarks", r.MaxMarks.ToString()), ("Grade", r.Grade), ("Status", r.Status)), r.Student, r.Exam, r.Subject, r.Obtained.ToString(), r.MaxMarks.ToString(), r.Grade, r.Status)),
            [Field("Student", "Student"), Field("Exam", "Exam"), Field("Subject", "Subject"), Field("Obtained", "Obtained Marks", "number"), Field("MaxMarks", "Max Marks", "number"), Field("Grade", "Grade"), Field("Status", "Status", "select", true, "Pass", "Fail")],
            [Filter("Exam", "Exam", "First Term Examination")]),

        "Timetables" => Page("Timetables", "Class Timetables", "Manage class timetable headers for each section.", "bi-table", "Timetable", Dash,
            ["Timetable", "Class", "Section", "Session", "Campus", "Status"],
            SampleData.Timetables.Select(t => Row(t.Id, Dict(("Name", t.Name), ("ClassName", t.ClassName), ("Section", t.Section), ("Session", t.Session), ("Campus", t.Campus), ("Status", t.Status)), t.Name, t.ClassName, t.Section, t.Session, t.Campus, t.Status)),
            [Field("Name", "Timetable Name"), Field("ClassName", "Class"), Field("Section", "Section", "select", true, "A", "B"), Field("Session", "Session"), Field("Campus", "Campus"), Field("Status", "Status", "select", true, "Active", "Inactive")]),

        "TimetablePeriods" => Page("TimetablePeriods", "Timetable Periods", "Manage period slots, subjects and teachers.", "bi-clock", "Timetable", Dash,
            ["Period", "Start", "End", "Day", "Class / Section", "Subject", "Teacher"],
            SampleData.TimetablePeriods.Select(p => Row(p.Id, Dict(("Period", p.Period), ("StartTime", p.StartTime), ("EndTime", p.EndTime), ("Day", p.Day), ("ClassSection", p.ClassSection), ("Subject", p.Subject), ("Teacher", p.Teacher)), p.Period, p.StartTime, p.EndTime, p.Day, p.ClassSection, p.Subject, p.Teacher)),
            [Field("Period", "Period"), Field("StartTime", "Start Time"), Field("EndTime", "End Time"), Field("Day", "Day", "select", true, "Monday", "Tuesday", "Wednesday", "Thursday", "Friday"), Field("ClassSection", "Class / Section"), Field("Subject", "Subject"), Field("Teacher", "Teacher")],
            [Filter("Day", "Day", "Monday", "Tuesday")]),

        "Announcements" => Page("Announcements", "Announcements", "Publish school notices for students, parents and staff.", "bi-megaphone", "Other Management", Dash,
            ["Title", "Audience", "Published On", "Status"],
            SampleData.Announcements.Select(a => Row(a.Id, Dict(("Title", a.Title), ("Message", a.Message), ("Audience", a.Audience), ("PublishedOn", a.PublishedOn), ("Status", a.Status)), a.Title, a.Audience, a.PublishedOn, a.Status)),
            [Field("Title", "Title"), Field("Message", "Message", "textarea"), Field("Audience", "Audience", "select", true, "All", "Students", "Parents", "Staff"), Field("PublishedOn", "Published On", "date"), Field("Status", "Status", "select", true, "Published", "Draft")],
            [Filter("Audience", "Audience", "All", "Students", "Parents", "Staff")]),

        "Notifications" => Page("Notifications", "Notifications", "Review system notifications sent to users.", "bi-bell", "Other Management", Dash,
            ["Title", "Recipient", "Created On", "Status"],
            SampleData.Notifications.Select(n => Row(n.Id, Dict(("Title", n.Title), ("Message", n.Message), ("Recipient", n.Recipient), ("CreatedOn", n.CreatedOn), ("Status", n.Status)), n.Title, n.Recipient, n.CreatedOn, n.Status)),
            [Field("Title", "Title"), Field("Message", "Message", "textarea"), Field("Recipient", "Recipient"), Field("CreatedOn", "Created On", "date"), Field("Status", "Status", "select", true, "Unread", "Read")],
            [Filter("Status", "Status", "Unread", "Read")]),

        "Transport" => Page("Transport", "Transport", "Manage routes, vehicles and assigned drivers.", "bi-bus-front", "Other Management", Dash,
            ["Route", "Coverage", "Vehicle No", "Driver", "Students", "Status"],
            SampleData.Transport.Select(t => Row(t.Id, Dict(("Route", t.Route), ("Coverage", t.Coverage), ("VehicleNo", t.VehicleNo), ("Driver", t.Driver), ("Students", t.Students.ToString()), ("Status", t.Status)), t.Route, t.Coverage, t.VehicleNo, t.Driver, t.Students.ToString(), t.Status)),
            [Field("Route", "Route"), Field("Coverage", "Coverage"), Field("VehicleNo", "Vehicle No"), Field("Driver", "Driver"), Field("Students", "Students", "number"), Field("Status", "Status", "select", true, "Active", "Maintenance")],
            [Filter("Status", "Status", "Active", "Maintenance")]),

        "LibraryBooks" => Page("LibraryBooks", "Library Books", "Manage library catalog, copies and availability.", "bi-bookshelf", "Other Management", Dash,
            ["Accession No", "Title", "Author", "Category", "Copies", "Available", "Status"],
            SampleData.LibraryBooks.Select(b => Row(b.Id, Dict(("AccessionNo", b.AccessionNo), ("Title", b.Title), ("Author", b.Author), ("Category", b.Category), ("Copies", b.Copies.ToString()), ("Available", b.Available.ToString()), ("Status", b.Status)), b.AccessionNo, b.Title, b.Author, b.Category, b.Copies.ToString(), b.Available.ToString(), b.Status)),
            [Field("AccessionNo", "Accession No"), Field("Title", "Title"), Field("Author", "Author"), Field("Category", "Category"), Field("Copies", "Copies", "number"), Field("Available", "Available", "number"), Field("Status", "Status", "select", true, "Available", "Low Stock", "Issued Out")],
            [Filter("Status", "Status", "Available", "Low Stock", "Issued Out")]),

        "BookIssues" => Page("BookIssues", "Book Issues", "Track issued, overdue and returned library books.", "bi-journal-arrow-up", "Other Management", Dash,
            ["Issue No", "Book", "Student", "Issued On", "Due Date", "Status"],
            SampleData.BookIssues.Select(b => Row(b.Id, Dict(("IssueNo", b.IssueNo), ("Book", b.Book), ("Student", b.Student), ("IssuedOn", b.IssuedOn), ("DueDate", b.DueDate), ("Status", b.Status)), b.IssueNo, b.Book, b.Student, b.IssuedOn, b.DueDate, b.Status)),
            [Field("IssueNo", "Issue No"), Field("Book", "Book"), Field("Student", "Student"), Field("IssuedOn", "Issued On", "date"), Field("DueDate", "Due Date", "date"), Field("Status", "Status", "select", true, "Issued", "Returned", "Overdue")],
            [Filter("Status", "Status", "Issued", "Returned", "Overdue")],
            addText: "Issue Book"),

        "Expenses" => Page("Expenses", "Expenses", "Record operational school expenses and vouchers.", "bi-wallet2", "Other Management", Dash,
            ["Voucher No", "Title", "Category", "Amount (PKR)", "Date", "Status"],
            SampleData.Expenses.Select(e => Row(e.Id, Dict(("VoucherNo", e.VoucherNo), ("Title", e.Title), ("Category", e.Category), ("Amount", e.Amount), ("Date", e.Date), ("Status", e.Status)), e.VoucherNo, e.Title, e.Category, e.Amount, e.Date, e.Status)),
            [Field("VoucherNo", "Voucher No"), Field("Title", "Title"), Field("Category", "Category", "select", true, "Utilities", "Academics", "Transport", "Library", "Administration", "Examination", "Maintenance"), Field("Amount", "Amount", "number"), Field("Date", "Date", "date"), Field("Status", "Status", "select", true, "Paid", "Pending")],
            [Filter("Status", "Status", "Paid", "Pending"), Filter("Category", "Category", "Utilities", "Academics", "Transport", "Library")]),

        _ => null
    };

    private static Dictionary<string, string> Dict(params (string Key, string Value)[] pairs) =>
        pairs.ToDictionary(p => p.Key, p => p.Value);
}
