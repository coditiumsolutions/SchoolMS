using SchoolMS.Models;
using static SchoolMS.Data.ModuleFactory;

namespace SchoolMS.Data;

public static class StudentModuleCatalog
{
    private const string Dash = "/Student/Dashboard";

    public static ModulePageViewModel? Get(string key) => key switch
    {
        "MyClass" => Page("MyClass", "My Class", "Your current class and section details.", "bi-easel", "My Academic Information", Dash,
            ["Class", "Section", "Class Teacher", "Campus", "Session", "Students"],
            [
                Row(1, Dict(("ClassName", "Grade 8"), ("Section", "A"), ("Teacher", "Ms. Ayesha Khan"), ("Campus", "Main Campus"), ("Session", "2026-2027"), ("Students", "30")), "Grade 8", "A", "Ms. Ayesha Khan", "Main Campus", "2026-2027", "30")
            ],
            [Field("ClassName", "Class"), Field("Section", "Section"), Field("Teacher", "Class Teacher"), Field("Campus", "Campus"), Field("Session", "Session"), Field("Students", "Students")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "MySubjects" => Page("MySubjects", "My Subjects", "Subjects assigned to Grade 8 for the current session.", "bi-book", "My Academic Information", Dash,
            ["Subject", "Code", "Teacher", "Type", "Status"],
            SampleData.Subjects.Where(s => s.ClassName == "Grade 8")
                .Select(s => Row(s.Id, Dict(("Name", s.Name), ("Code", s.Code), ("Teacher", s.Teacher), ("Type", s.Type), ("Status", s.Status)), s.Name, s.Code, s.Teacher, s.Type, s.Status)),
            [Field("Name", "Subject"), Field("Code", "Code"), Field("Teacher", "Teacher"), Field("Type", "Type"), Field("Status", "Status")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "MyAttendance" => Page("MyAttendance", "My Attendance", "Your daily attendance record for this session.", "bi-calendar-check", "Attendance", Dash,
            ["Date", "Class", "Section", "Status", "Time In"],
            SampleData.StudentAttendance.Where(a => a.Student == "Ahmed Raza")
                .Select(a => Row(a.Id, Dict(("Date", a.Date), ("ClassName", a.ClassName), ("Section", a.Section), ("Status", a.Status), ("TimeIn", a.TimeIn)), a.Date, a.ClassName, a.Section, a.Status, a.TimeIn)),
            [Field("Date", "Date"), Field("ClassName", "Class"), Field("Section", "Section"), Field("Status", "Status"), Field("TimeIn", "Time In")],
            [Filter("Status", "Status", "Present", "Late", "Leave", "Absent")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "FeeVouchers" => Page("FeeVouchers", "My Fee Vouchers", "Fee vouchers issued to your student account.", "bi-file-earmark-text", "Fees", Dash,
            ["Voucher No", "Period", "Amount (PKR)", "Due Date", "Status"],
            SampleData.FeeVouchers.Where(v => v.Student == "Ahmed Raza")
                .Select(v => Row(v.Id, Dict(("VoucherNo", v.VoucherNo), ("Period", v.Period), ("Amount", v.Amount), ("DueDate", v.DueDate), ("Status", v.Status)), v.VoucherNo, v.Period, v.Amount, v.DueDate, v.Status)),
            [Field("VoucherNo", "Voucher No"), Field("Period", "Period"), Field("Amount", "Amount"), Field("DueDate", "Due Date"), Field("Status", "Status")],
            [Filter("Status", "Status", "Paid", "Unpaid")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "PaymentHistory" => Page("PaymentHistory", "Payment History", "Payments recorded against your fee vouchers.", "bi-credit-card", "Fees", Dash,
            ["Receipt No", "Voucher No", "Amount (PKR)", "Paid On", "Method", "Status"],
            SampleData.FeePayments.Where(p => p.Student == "Ahmed Raza")
                .Select(p => Row(p.Id, Dict(("ReceiptNo", p.ReceiptNo), ("VoucherNo", p.VoucherNo), ("Amount", p.Amount), ("PaidOn", p.PaidOn), ("Method", p.Method), ("Status", p.Status)), p.ReceiptNo, p.VoucherNo, p.Amount, p.PaidOn, p.Method, p.Status)),
            [Field("ReceiptNo", "Receipt No"), Field("VoucherNo", "Voucher No"), Field("Amount", "Amount"), Field("PaidOn", "Paid On"), Field("Method", "Method"), Field("Status", "Status")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "OutstandingFees" => Page("OutstandingFees", "Outstanding Fees", "Any unpaid or partially paid fee items.", "bi-exclamation-circle", "Fees", Dash,
            ["Voucher No", "Period", "Amount (PKR)", "Due Date", "Status"],
            SampleData.FeeVouchers.Where(v => v.Student == "Ahmed Raza" && v.Status != "Paid")
                .Select(v => Row(v.Id, Dict(("VoucherNo", v.VoucherNo), ("Period", v.Period), ("Amount", v.Amount), ("DueDate", v.DueDate), ("Status", v.Status)), v.VoucherNo, v.Period, v.Amount, v.DueDate, v.Status))
                .DefaultIfEmpty(Row(0, Dict(("VoucherNo", "-"), ("Period", "No outstanding dues"), ("Amount", "0"), ("DueDate", "-"), ("Status", "Clear")), "-", "No outstanding dues", "0", "-", "Clear")),
            [Field("VoucherNo", "Voucher No"), Field("Period", "Period"), Field("Amount", "Amount"), Field("DueDate", "Due Date"), Field("Status", "Status")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "ExamSchedule" => Page("ExamSchedule", "Exam Schedule", "Upcoming examination papers for Grade 8.", "bi-calendar-event", "Examinations", Dash,
            ["Exam", "Subject", "Date", "Time", "Max Marks"],
            SampleData.ExamSubjects.Where(e => e.ClassName == "Grade 8" && e.Exam.Contains("Mid Term"))
                .Select(e => Row(e.Id, Dict(("Exam", e.Exam), ("Subject", e.Subject), ("Date", e.Date), ("Time", e.Time), ("MaxMarks", e.MaxMarks)), e.Exam, e.Subject, e.Date, e.Time, e.MaxMarks)),
            [Field("Exam", "Exam"), Field("Subject", "Subject"), Field("Date", "Date"), Field("Time", "Time"), Field("MaxMarks", "Max Marks")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "MyResults" => Page("MyResults", "My Results", "Your published examination results.", "bi-clipboard-data", "Examinations", Dash,
            ["Exam", "Subject", "Marks", "Grade", "Status"],
            SampleData.ExamResults.Where(r => r.Student == "Ahmed Raza")
                .Select(r => Row(r.Id, Dict(("Exam", r.Exam), ("Subject", r.Subject), ("Marks", $"{r.Obtained}/{r.MaxMarks}"), ("Grade", r.Grade), ("Status", r.Status)), r.Exam, r.Subject, $"{r.Obtained}/{r.MaxMarks}", r.Grade, r.Status)),
            [Field("Exam", "Exam"), Field("Subject", "Subject"), Field("Marks", "Marks"), Field("Grade", "Grade"), Field("Status", "Status")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "Announcements" => Page("Announcements", "Announcements", "School notices for students.", "bi-megaphone", "Communication", Dash,
            ["Title", "Audience", "Published On", "Status"],
            SampleData.Announcements.Where(a => a.Audience is "All" or "Students")
                .Select(a => Row(a.Id, Dict(("Title", a.Title), ("Message", a.Message), ("Audience", a.Audience), ("PublishedOn", a.PublishedOn), ("Status", a.Status)), a.Title, a.Audience, a.PublishedOn, a.Status)),
            [Field("Title", "Title"), Field("Message", "Message", "textarea"), Field("Audience", "Audience"), Field("PublishedOn", "Published On"), Field("Status", "Status")],
            showAdd: false, allowEdit: false, allowDelete: false),

        "Notifications" => Page("Notifications", "Notifications", "Your latest account notifications.", "bi-bell", "Communication", Dash,
            ["Title", "Message", "Created On", "Status"],
            SampleData.Notifications.Where(n => n.Recipient is "Ahmed Raza" or "Students")
                .Select(n => Row(n.Id, Dict(("Title", n.Title), ("Message", n.Message), ("CreatedOn", n.CreatedOn), ("Status", n.Status)), n.Title, n.Message, n.CreatedOn, n.Status)),
            [Field("Title", "Title"), Field("Message", "Message", "textarea"), Field("CreatedOn", "Created On"), Field("Status", "Status")],
            [Filter("Status", "Status", "Unread", "Read")],
            showAdd: false, allowEdit: false, allowDelete: false),

        _ => null
    };

    private static Dictionary<string, string> Dict(params (string Key, string Value)[] pairs) =>
        pairs.ToDictionary(p => p.Key, p => p.Value);
}
