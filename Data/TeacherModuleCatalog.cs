using SchoolMS.Models;
using static SchoolMS.Data.ModuleFactory;

namespace SchoolMS.Data;

public static class TeacherModuleCatalog
{
    private const string Dash = "/Teacher/Dashboard";

    public static ModulePageViewModel? Get(string key) => key switch
    {
        "MyClasses" => Page("MyClasses", "My Classes", "Classes currently assigned to you for the 2026-2027 session.", "bi-easel", "My Classes", Dash,
            ["Class", "Section", "Subject", "Students", "Room", "Schedule"],
            [
                Row(1, Dict(("ClassName", "Grade 8"), ("Section", "A"), ("Subject", "English"), ("Students", "30"), ("Room", "R-12"), ("Schedule", "Mon-Fri")), "Grade 8", "A", "English", "30", "R-12", "Mon-Fri"),
                Row(2, Dict(("ClassName", "Grade 9"), ("Section", "A"), ("Subject", "English"), ("Students", "27"), ("Room", "R-14"), ("Schedule", "Mon-Fri")), "Grade 9", "A", "English", "27", "R-14", "Mon-Fri")
            ],
            [Field("ClassName", "Class"), Field("Section", "Section"), Field("Subject", "Subject"), Field("Students", "Students", "number"), Field("Room", "Room"), Field("Schedule", "Schedule")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "MyStudents" => Page("MyStudents", "My Students", "Students enrolled in your assigned classes.", "bi-people", "My Classes", Dash,
            ["Admission No", "Student", "Class", "Section", "Guardian", "Status"],
            SampleData.Students.Where(s => (s.ClassName == "Grade 8" && s.Section == "A") || (s.ClassName == "Grade 9" && s.Section == "A"))
                .Select(s => Row(s.Id, Dict(("AdmissionNo", s.AdmissionNo), ("Name", s.Name), ("ClassName", s.ClassName), ("Section", s.Section), ("Guardian", s.Guardian), ("Status", s.Status)), s.AdmissionNo, s.Name, s.ClassName, s.Section, s.Guardian, s.Status)),
            [Field("AdmissionNo", "Admission No"), Field("Name", "Student"), Field("ClassName", "Class"), Field("Section", "Section"), Field("Guardian", "Guardian"), Field("Status", "Status")],
            [Filter("ClassName", "Class", "Grade 8", "Grade 9")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "Subjects" => Page("Subjects", "Subjects", "Subjects you teach in the current session.", "bi-book", "My Classes", Dash,
            ["Subject", "Code", "Class", "Type", "Status"],
            [
                Row(1, Dict(("Name", "English"), ("Code", "ENG-08"), ("ClassName", "Grade 8"), ("Type", "Core"), ("Status", "Active")), "English", "ENG-08", "Grade 8", "Core", "Active"),
                Row(2, Dict(("Name", "English"), ("Code", "ENG-09"), ("ClassName", "Grade 9"), ("Type", "Core"), ("Status", "Active")), "English", "ENG-09", "Grade 9", "Core", "Active")
            ],
            [Field("Name", "Subject"), Field("Code", "Code"), Field("ClassName", "Class"), Field("Type", "Type"), Field("Status", "Status")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "AttendanceHistory" => Page("AttendanceHistory", "Attendance History", "Previously submitted attendance for your classes.", "bi-clock-history", "Attendance", Dash,
            ["Date", "Class", "Section", "Present", "Absent", "Late"],
            [
                Row(1, Dict(("Date", "21 Dec 2026"), ("ClassName", "Grade 8"), ("Section", "A"), ("Present", "28"), ("Absent", "1"), ("Late", "1")), "21 Dec 2026", "Grade 8", "A", "28", "1", "1"),
                Row(2, Dict(("Date", "20 Dec 2026"), ("ClassName", "Grade 8"), ("Section", "A"), ("Present", "29"), ("Absent", "1"), ("Late", "0")), "20 Dec 2026", "Grade 8", "A", "29", "1", "0"),
                Row(3, Dict(("Date", "20 Dec 2026"), ("ClassName", "Grade 9"), ("Section", "A"), ("Present", "26"), ("Absent", "1"), ("Late", "0")), "20 Dec 2026", "Grade 9", "A", "26", "1", "0"),
                Row(4, Dict(("Date", "19 Dec 2026"), ("ClassName", "Grade 8"), ("Section", "A"), ("Present", "30"), ("Absent", "0"), ("Late", "0")), "19 Dec 2026", "Grade 8", "A", "30", "0", "0"),
                Row(5, Dict(("Date", "18 Dec 2026"), ("ClassName", "Grade 9"), ("Section", "A"), ("Present", "25"), ("Absent", "1"), ("Late", "1")), "18 Dec 2026", "Grade 9", "A", "25", "1", "1")
            ],
            [Field("Date", "Date"), Field("ClassName", "Class"), Field("Section", "Section"), Field("Present", "Present"), Field("Absent", "Absent"), Field("Late", "Late")],
            [Filter("ClassName", "Class", "Grade 8", "Grade 9")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "ExamSchedule" => Page("ExamSchedule", "Exam Schedule", "Upcoming examination papers for your assigned classes.", "bi-calendar-event", "Examinations", Dash,
            ["Exam", "Class", "Subject", "Date", "Time", "Max Marks"],
            SampleData.ExamSubjects.Where(e => e.Subject.Contains("English") || e.ClassName == "Grade 8")
                .Select(e => Row(e.Id, Dict(("Exam", e.Exam), ("ClassName", e.ClassName), ("Subject", e.Subject), ("Date", e.Date), ("Time", e.Time), ("MaxMarks", e.MaxMarks)), e.Exam, e.ClassName, e.Subject, e.Date, e.Time, e.MaxMarks)),
            [Field("Exam", "Exam"), Field("ClassName", "Class"), Field("Subject", "Subject"), Field("Date", "Date"), Field("Time", "Time"), Field("MaxMarks", "Max Marks")],
            [Filter("Exam", "Exam", "Mid Term Examination", "First Term Examination")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "StudentResults" => Page("StudentResults", "Student Results", "Compiled results for students in your classes.", "bi-clipboard-data", "Examinations", Dash,
            ["Student", "Exam", "Subject", "Obtained", "Grade", "Status"],
            SampleData.ExamResults.Where(r => r.Subject == "English")
                .Select(r => Row(r.Id, Dict(("Student", r.Student), ("Exam", r.Exam), ("Subject", r.Subject), ("Obtained", r.Obtained.ToString()), ("Grade", r.Grade), ("Status", r.Status)), r.Student, r.Exam, r.Subject, $"{r.Obtained}/{r.MaxMarks}", r.Grade, r.Status)),
            [Field("Student", "Student"), Field("Exam", "Exam"), Field("Subject", "Subject"), Field("Obtained", "Obtained"), Field("Grade", "Grade"), Field("Status", "Status")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "Announcements" => Page("Announcements", "Announcements", "School notices relevant to teaching staff.", "bi-megaphone", "Communication", Dash,
            ["Title", "Audience", "Published On", "Status"],
            SampleData.Announcements.Where(a => a.Audience is "All" or "Staff")
                .Select(a => Row(a.Id, Dict(("Title", a.Title), ("Message", a.Message), ("Audience", a.Audience), ("PublishedOn", a.PublishedOn), ("Status", a.Status)), a.Title, a.Audience, a.PublishedOn, a.Status)),
            [Field("Title", "Title"), Field("Message", "Message", "textarea"), Field("Audience", "Audience"), Field("PublishedOn", "Published On"), Field("Status", "Status")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "Notifications" => Page("Notifications", "Notifications", "Your latest system notifications.", "bi-bell", "Communication", Dash,
            ["Title", "Message", "Created On", "Status"],
            SampleData.Notifications.Where(n => n.Recipient is "Ayesha Khan" or "Students" or "Admin")
                .Select(n => Row(n.Id, Dict(("Title", n.Title), ("Message", n.Message), ("CreatedOn", n.CreatedOn), ("Status", n.Status)), n.Title, n.Message, n.CreatedOn, n.Status)),
            [Field("Title", "Title"), Field("Message", "Message", "textarea"), Field("CreatedOn", "Created On"), Field("Status", "Status")],
            [Filter("Status", "Status", "Unread", "Read")],
            showAdd: false, allowEdit: false, allowDelete: false),

        _ => null
    };

    private static Dictionary<string, string> Dict(params (string Key, string Value)[] pairs) =>
        pairs.ToDictionary(p => p.Key, p => p.Value);
}
