namespace SchoolMS.Data;

public static class SampleData
{
    public const string SchoolName = "Crescent International School";
    public const string CurrentSession = "2026-2027";
    public const string Today = "21 Dec 2026";

    public static readonly List<SchoolItem> Schools =
    [
        new(1, "Crescent International School", "CIS", "Lahore", "042-111-222-333", "info@crescent.edu.pk", "Active"),
        new(2, "Crescent Junior Campus", "CJC", "Lahore", "042-111-222-334", "junior@crescent.edu.pk", "Active")
    ];

    public static readonly List<BranchItem> Branches =
    [
        new(1, "Main Campus", "CIS", "Gulberg III, Lahore", "Mr. Imran Qureshi", "042-35781200", "Active"),
        new(2, "Johar Town Campus", "CIS", "Johar Town, Lahore", "Ms. Sana Malik", "042-35112200", "Active"),
        new(3, "Junior Campus", "CJC", "Model Town, Lahore", "Mrs. Farah Ahmed", "042-35880011", "Active")
    ];

    public static readonly List<SessionItem> AcademicSessions =
    [
        new(1, "2026-2027", "01 Apr 2026", "31 Mar 2027", "Current"),
        new(2, "2025-2026", "01 Apr 2025", "31 Mar 2026", "Closed"),
        new(3, "2024-2025", "01 Apr 2024", "31 Mar 2025", "Closed")
    ];

    public static readonly List<ClassItem> Classes =
    [
        new(1, "Grade 6", "Main Campus", "2026-2027", 2, 64, "Active"),
        new(2, "Grade 7", "Main Campus", "2026-2027", 2, 61, "Active"),
        new(3, "Grade 8", "Main Campus", "2026-2027", 2, 58, "Active"),
        new(4, "Grade 9", "Main Campus", "2026-2027", 2, 54, "Active"),
        new(5, "Grade 10", "Main Campus", "2026-2027", 2, 52, "Active"),
        new(6, "Grade 4", "Junior Campus", "2026-2027", 2, 48, "Active"),
        new(7, "Grade 5", "Junior Campus", "2026-2027", 2, 46, "Active"),
        new(8, "Grade 8", "Johar Town Campus", "2026-2027", 1, 28, "Active")
    ];

    public static readonly List<SectionItem> Sections =
    [
        new(1, "A", "Grade 8", "Main Campus", "Ms. Ayesha Khan", 30, "Active"),
        new(2, "B", "Grade 8", "Main Campus", "Mr. Bilal Hussain", 28, "Active"),
        new(3, "A", "Grade 9", "Main Campus", "Ms. Hina Rauf", 27, "Active"),
        new(4, "B", "Grade 9", "Main Campus", "Mr. Usman Tariq", 27, "Active"),
        new(5, "A", "Grade 10", "Main Campus", "Ms. Nadia Shah", 26, "Active"),
        new(6, "A", "Grade 7", "Main Campus", "Mr. Kamran Ali", 31, "Active"),
        new(7, "A", "Grade 6", "Main Campus", "Ms. Rabia Noor", 32, "Active"),
        new(8, "A", "Grade 5", "Junior Campus", "Ms. Mehwish Iqbal", 23, "Active")
    ];

    public static readonly List<SubjectItem> Subjects =
    [
        new(1, "English", "ENG-08", "Grade 8", "Ms. Ayesha Khan", "Core", "Active"),
        new(2, "Mathematics", "MTH-08", "Grade 8", "Mr. Bilal Hussain", "Core", "Active"),
        new(3, "Science", "SCI-08", "Grade 8", "Ms. Hina Rauf", "Core", "Active"),
        new(4, "Urdu", "URD-08", "Grade 8", "Mr. Kamran Ali", "Core", "Active"),
        new(5, "Computer Science", "CMP-08", "Grade 8", "Mr. Usman Tariq", "Elective", "Active"),
        new(6, "Islamiat", "ISL-08", "Grade 8", "Ms. Nadia Shah", "Core", "Active"),
        new(7, "Pakistan Studies", "PST-09", "Grade 9", "Ms. Rabia Noor", "Core", "Active"),
        new(8, "Physics", "PHY-10", "Grade 10", "Mr. Faisal Mehmood", "Core", "Active"),
        new(9, "Chemistry", "CHM-10", "Grade 10", "Ms. Saima Javed", "Core", "Active"),
        new(10, "Art & Design", "ART-06", "Grade 6", "Ms. Mehwish Iqbal", "Elective", "Active")
    ];

    public static readonly List<UserItem> Users =
    [
        new(1, "admin", "System Administrator", "Admin", "admin@crescent.edu.pk", "0300-1112233", "Active"),
        new(2, "ayesha.khan", "Ayesha Khan", "Teacher", "ayesha.khan@crescent.edu.pk", "0301-2223344", "Active"),
        new(3, "bilal.hussain", "Bilal Hussain", "Teacher", "bilal.hussain@crescent.edu.pk", "0302-3334455", "Active"),
        new(4, "ahmed.raza", "Ahmed Raza", "Student", "ahmed.raza@crescent.edu.pk", "0311-4445566", "Active"),
        new(5, "fatima.noor", "Fatima Noor", "Student", "fatima.noor@crescent.edu.pk", "0312-5556677", "Active"),
        new(6, "hina.rauf", "Hina Rauf", "Teacher", "hina.rauf@crescent.edu.pk", "0303-6667788", "Active"),
        new(7, "accounts.officer", "Naveed Akhtar", "Staff", "naveed.akhtar@crescent.edu.pk", "0304-7778899", "Active"),
        new(8, "librarian", "Saima Javed", "Staff", "saima.javed@crescent.edu.pk", "0305-8889900", "Active"),
        new(9, "zain.ali", "Zain Ali", "Student", "zain.ali@crescent.edu.pk", "0313-9990011", "Active"),
        new(10, "principal", "Imran Qureshi", "Admin", "principal@crescent.edu.pk", "0300-0001122", "Active")
    ];

    public static readonly List<RoleItem> Roles =
    [
        new(1, "Admin", "Full access to school operations and configuration.", 2, "Active"),
        new(2, "Teacher", "Access to assigned classes, attendance and examinations.", 18, "Active"),
        new(3, "Student", "Access to personal academic, fee and result information.", 411, "Active"),
        new(4, "Staff", "Access to assigned operational modules.", 14, "Active")
    ];

    public static readonly List<UserRoleItem> UserRoles =
    [
        new(1, "admin", "Admin", "Main Campus", "01 Apr 2026", "Active"),
        new(2, "principal", "Admin", "Main Campus", "01 Apr 2026", "Active"),
        new(3, "ayesha.khan", "Teacher", "Main Campus", "01 Apr 2026", "Active"),
        new(4, "bilal.hussain", "Teacher", "Main Campus", "01 Apr 2026", "Active"),
        new(5, "hina.rauf", "Teacher", "Main Campus", "01 Apr 2026", "Active"),
        new(6, "ahmed.raza", "Student", "Main Campus", "12 Apr 2026", "Active"),
        new(7, "fatima.noor", "Student", "Main Campus", "12 Apr 2026", "Active"),
        new(8, "zain.ali", "Student", "Main Campus", "14 Apr 2026", "Active"),
        new(9, "accounts.officer", "Staff", "Main Campus", "01 Apr 2026", "Active"),
        new(10, "librarian", "Staff", "Main Campus", "01 Apr 2026", "Active")
    ];

    public static readonly List<EmployeeItem> Employees =
    [
        new(1, "EMP-001", "Ayesha Khan", "Teaching", "Senior Teacher", "English", "0301-2223344", "Active"),
        new(2, "EMP-002", "Bilal Hussain", "Teaching", "Teacher", "Mathematics", "0302-3334455", "Active"),
        new(3, "EMP-003", "Hina Rauf", "Teaching", "Teacher", "Science", "0303-6667788", "Active"),
        new(4, "EMP-004", "Usman Tariq", "Teaching", "Teacher", "Computer Science", "0306-1212121", "Active"),
        new(5, "EMP-005", "Nadia Shah", "Teaching", "Senior Teacher", "Islamiat", "0307-2323232", "Active"),
        new(6, "EMP-006", "Kamran Ali", "Teaching", "Teacher", "Urdu", "0308-3434343", "Active"),
        new(7, "EMP-007", "Naveed Akhtar", "Accounts", "Accounts Officer", "Finance", "0304-7778899", "Active"),
        new(8, "EMP-008", "Saima Javed", "Library", "Librarian", "Library", "0305-8889900", "Active"),
        new(9, "EMP-009", "Imran Qureshi", "Administration", "Principal", "Leadership", "0300-0001122", "Active"),
        new(10, "EMP-010", "Farah Ahmed", "Administration", "Vice Principal", "Junior Campus", "0309-4545454", "Active")
    ];

    public static readonly List<DepartmentItem> Departments =
    [
        new(1, "Administration", "ADM", "Imran Qureshi", 8, "Active"),
        new(2, "Teaching", "TCH", "Ayesha Khan", 18, "Active"),
        new(3, "Accounts", "ACC", "Naveed Akhtar", 4, "Active"),
        new(4, "Library", "LIB", "Saima Javed", 2, "Active"),
        new(5, "Transport", "TRN", "Shahid Mehmood", 6, "Active"),
        new(6, "Examination", "EXM", "Hina Rauf", 3, "Active")
    ];

    public static readonly List<DesignationItem> Designations =
    [
        new(1, "Principal", "Administration", "School leadership and academic oversight.", "Active"),
        new(2, "Vice Principal", "Administration", "Campus operations and student affairs.", "Active"),
        new(3, "Senior Teacher", "Teaching", "Lead teacher for a subject or grade.", "Active"),
        new(4, "Teacher", "Teaching", "Classroom instruction and assessment.", "Active"),
        new(5, "Accounts Officer", "Accounts", "Fee collection and expense control.", "Active"),
        new(6, "Librarian", "Library", "Library operations and book issues.", "Active"),
        new(7, "Transport Incharge", "Transport", "Route planning and vehicle supervision.", "Active"),
        new(8, "Exam Controller", "Examination", "Exam scheduling and result compilation.", "Active")
    ];

    public static readonly List<StudentItem> Students =
    [
        new(1, "STU-0801", "Ahmed Raza", "Grade 8", "A", "Male", "12 Apr 2013", "Raza Ahmed", "Active"),
        new(2, "STU-0802", "Fatima Noor", "Grade 8", "A", "Female", "03 Jul 2013", "Noor Hassan", "Active"),
        new(3, "STU-0803", "Zain Ali", "Grade 8", "A", "Male", "19 Jan 2013", "Ali Raza", "Active"),
        new(4, "STU-0804", "Maryam Khan", "Grade 8", "A", "Female", "22 Sep 2013", "Khalid Khan", "Active"),
        new(5, "STU-0805", "Hassan Iqbal", "Grade 8", "B", "Male", "08 May 2013", "Iqbal Hussain", "Active"),
        new(6, "STU-0901", "Areeba Shah", "Grade 9", "A", "Female", "14 Feb 2012", "Shahid Shah", "Active"),
        new(7, "STU-0902", "Omar Farooq", "Grade 9", "A", "Male", "27 Nov 2012", "Farooq Ahmed", "Active"),
        new(8, "STU-1001", "Hira Malik", "Grade 10", "A", "Female", "05 Aug 2011", "Malik Asif", "Active"),
        new(9, "STU-0701", "Ibrahim Sheikh", "Grade 7", "A", "Male", "11 Oct 2014", "Sheikh Naveed", "Active"),
        new(10, "STU-0601", "Laiba Aslam", "Grade 6", "A", "Female", "30 Mar 2015", "Aslam Pervez", "Active"),
        new(11, "STU-0806", "Daniyal Ahmed", "Grade 8", "B", "Male", "16 Jun 2013", "Ahmed Nawaz", "Active"),
        new(12, "STU-0501", "Eman Tariq", "Grade 5", "A", "Female", "09 Dec 2016", "Tariq Mehmood", "Active")
    ];

    public static readonly List<GuardianItem> Guardians =
    [
        new(1, "Raza Ahmed", "Father", "Ahmed Raza", "0321-1112233", "raza.ahmed@email.com", "Gulberg, Lahore"),
        new(2, "Noor Hassan", "Father", "Fatima Noor", "0322-2223344", "noor.hassan@email.com", "DHA Phase 5, Lahore"),
        new(3, "Ali Raza", "Father", "Zain Ali", "0323-3334455", "ali.raza@email.com", "Johar Town, Lahore"),
        new(4, "Khalid Khan", "Father", "Maryam Khan", "0324-4445566", "khalid.khan@email.com", "Model Town, Lahore"),
        new(5, "Sadia Iqbal", "Mother", "Hassan Iqbal", "0325-5556677", "sadia.iqbal@email.com", "Garden Town, Lahore"),
        new(6, "Shahid Shah", "Father", "Areeba Shah", "0326-6667788", "shahid.shah@email.com", "Cantt, Lahore"),
        new(7, "Farooq Ahmed", "Father", "Omar Farooq", "0327-7778899", "farooq.ahmed@email.com", "Wapda Town, Lahore"),
        new(8, "Malik Asif", "Father", "Hira Malik", "0328-8889900", "malik.asif@email.com", "Bahria Town, Lahore"),
        new(9, "Sheikh Naveed", "Father", "Ibrahim Sheikh", "0329-9990011", "naveed.sheikh@email.com", "Faisal Town, Lahore"),
        new(10, "Aslam Pervez", "Father", "Laiba Aslam", "0330-0001122", "aslam.pervez@email.com", "Iqbal Town, Lahore")
    ];

    public static readonly List<StudentGuardianItem> StudentGuardians =
    [
        new(1, "Ahmed Raza", "Raza Ahmed", "Father", "Yes", "0321-1112233"),
        new(2, "Fatima Noor", "Noor Hassan", "Father", "Yes", "0322-2223344"),
        new(3, "Zain Ali", "Ali Raza", "Father", "Yes", "0323-3334455"),
        new(4, "Maryam Khan", "Khalid Khan", "Father", "Yes", "0324-4445566"),
        new(5, "Hassan Iqbal", "Sadia Iqbal", "Mother", "Yes", "0325-5556677"),
        new(6, "Areeba Shah", "Shahid Shah", "Father", "Yes", "0326-6667788"),
        new(7, "Omar Farooq", "Farooq Ahmed", "Father", "Yes", "0327-7778899"),
        new(8, "Hira Malik", "Malik Asif", "Father", "Yes", "0328-8889900"),
        new(9, "Ibrahim Sheikh", "Sheikh Naveed", "Father", "Yes", "0329-9990011"),
        new(10, "Laiba Aslam", "Aslam Pervez", "Father", "Yes", "0330-0001122")
    ];

    public static readonly List<AdmissionItem> Admissions =
    [
        new(1, "ADM-2026-041", "Ahmed Raza", "Grade 8", "12 Apr 2026", "Main Campus", "Approved"),
        new(2, "ADM-2026-042", "Fatima Noor", "Grade 8", "12 Apr 2026", "Main Campus", "Approved"),
        new(3, "ADM-2026-048", "Zain Ali", "Grade 8", "14 Apr 2026", "Main Campus", "Approved"),
        new(4, "ADM-2026-055", "Mahnoor Sheikh", "Grade 6", "18 Dec 2026", "Main Campus", "Pending"),
        new(5, "ADM-2026-056", "Rayyan Malik", "Grade 7", "19 Dec 2026", "Johar Town Campus", "Pending"),
        new(6, "ADM-2026-057", "Anaya Qureshi", "Grade 5", "20 Dec 2026", "Junior Campus", "In Review"),
        new(7, "ADM-2026-039", "Hira Malik", "Grade 10", "08 Apr 2026", "Main Campus", "Approved"),
        new(8, "ADM-2026-058", "Saadullah Khan", "Grade 9", "21 Dec 2026", "Main Campus", "Pending")
    ];

    public static readonly List<EnrollmentItem> StudentEnrollments =
    [
        new(1, "STU-0801", "Ahmed Raza", "2026-2027", "Grade 8", "A", "12 Apr 2026", "Enrolled"),
        new(2, "STU-0802", "Fatima Noor", "2026-2027", "Grade 8", "A", "12 Apr 2026", "Enrolled"),
        new(3, "STU-0803", "Zain Ali", "2026-2027", "Grade 8", "A", "14 Apr 2026", "Enrolled"),
        new(4, "STU-0804", "Maryam Khan", "2026-2027", "Grade 8", "A", "15 Apr 2026", "Enrolled"),
        new(5, "STU-0901", "Areeba Shah", "2026-2027", "Grade 9", "A", "10 Apr 2026", "Enrolled"),
        new(6, "STU-1001", "Hira Malik", "2026-2027", "Grade 10", "A", "08 Apr 2026", "Enrolled"),
        new(7, "STU-0701", "Ibrahim Sheikh", "2026-2027", "Grade 7", "A", "11 Apr 2026", "Enrolled"),
        new(8, "STU-0601", "Laiba Aslam", "2026-2027", "Grade 6", "A", "11 Apr 2026", "Enrolled"),
        new(9, "STU-0805", "Hassan Iqbal", "2026-2027", "Grade 8", "B", "13 Apr 2026", "Enrolled"),
        new(10, "STU-0501", "Eman Tariq", "2026-2027", "Grade 5", "A", "09 Apr 2026", "Enrolled")
    ];

    public static readonly List<FeeCategoryItem> FeeCategories =
    [
        new(1, "Tuition Fee", "Monthly academic tuition", "Monthly", "Active"),
        new(2, "Admission Fee", "One-time admission charges", "One-time", "Active"),
        new(3, "Transport Fee", "Optional school transport", "Monthly", "Active"),
        new(4, "Examination Fee", "Term examination charges", "Term", "Active"),
        new(5, "Library Fee", "Library membership and resources", "Annual", "Active"),
        new(6, "Lab Fee", "Science and computer lab usage", "Term", "Active")
    ];

    public static readonly List<FeeStructureItem> FeeStructures =
    [
        new(1, "Grade 8", "Tuition Fee", "2026-2027", "12,500", "Monthly", "Active"),
        new(2, "Grade 8", "Transport Fee", "2026-2027", "3,000", "Monthly", "Active"),
        new(3, "Grade 8", "Examination Fee", "2026-2027", "2,500", "Term", "Active"),
        new(4, "Grade 9", "Tuition Fee", "2026-2027", "13,500", "Monthly", "Active"),
        new(5, "Grade 10", "Tuition Fee", "2026-2027", "14,500", "Monthly", "Active"),
        new(6, "Grade 6", "Tuition Fee", "2026-2027", "10,500", "Monthly", "Active"),
        new(7, "Grade 8", "Admission Fee", "2026-2027", "25,000", "One-time", "Active"),
        new(8, "Grade 10", "Lab Fee", "2026-2027", "1,800", "Term", "Active")
    ];

    public static readonly List<StudentFeeItem> StudentFees =
    [
        new(1, "Ahmed Raza", "Grade 8", "Tuition Fee", "Dec 2026", "12,500", "Paid"),
        new(2, "Fatima Noor", "Grade 8", "Tuition Fee", "Dec 2026", "12,500", "Paid"),
        new(3, "Zain Ali", "Grade 8", "Tuition Fee", "Dec 2026", "12,500", "Pending"),
        new(4, "Maryam Khan", "Grade 8", "Transport Fee", "Dec 2026", "3,000", "Paid"),
        new(5, "Areeba Shah", "Grade 9", "Tuition Fee", "Dec 2026", "13,500", "Partial"),
        new(6, "Hira Malik", "Grade 10", "Tuition Fee", "Dec 2026", "14,500", "Paid"),
        new(7, "Ibrahim Sheikh", "Grade 7", "Tuition Fee", "Dec 2026", "11,500", "Pending"),
        new(8, "Laiba Aslam", "Grade 6", "Tuition Fee", "Dec 2026", "10,500", "Paid"),
        new(9, "Hassan Iqbal", "Grade 8", "Examination Fee", "Term 1", "2,500", "Paid"),
        new(10, "Omar Farooq", "Grade 9", "Tuition Fee", "Dec 2026", "13,500", "Pending")
    ];

    public static readonly List<FeeVoucherItem> FeeVouchers =
    [
        new(1, "FV-2026-1201", "Ahmed Raza", "Dec 2026", "15,500", "05 Dec 2026", "Paid"),
        new(2, "FV-2026-1202", "Fatima Noor", "Dec 2026", "12,500", "05 Dec 2026", "Paid"),
        new(3, "FV-2026-1203", "Zain Ali", "Dec 2026", "12,500", "05 Dec 2026", "Unpaid"),
        new(4, "FV-2026-1204", "Maryam Khan", "Dec 2026", "15,500", "05 Dec 2026", "Paid"),
        new(5, "FV-2026-1205", "Areeba Shah", "Dec 2026", "13,500", "05 Dec 2026", "Partial"),
        new(6, "FV-2026-1206", "Hira Malik", "Dec 2026", "16,300", "05 Dec 2026", "Paid"),
        new(7, "FV-2026-1207", "Ibrahim Sheikh", "Dec 2026", "11,500", "05 Dec 2026", "Unpaid"),
        new(8, "FV-2026-1208", "Omar Farooq", "Dec 2026", "13,500", "05 Dec 2026", "Unpaid"),
        new(9, "FV-2026-1101", "Ahmed Raza", "Nov 2026", "15,500", "05 Nov 2026", "Paid"),
        new(10, "FV-2026-1001", "Ahmed Raza", "Oct 2026", "15,500", "05 Oct 2026", "Paid")
    ];

    public static readonly List<FeePaymentItem> FeePayments =
    [
        new(1, "PAY-9081", "FV-2026-1201", "Ahmed Raza", "15,500", "03 Dec 2026", "Bank Transfer", "Completed"),
        new(2, "PAY-9082", "FV-2026-1202", "Fatima Noor", "12,500", "04 Dec 2026", "Cash", "Completed"),
        new(3, "PAY-9083", "FV-2026-1204", "Maryam Khan", "15,500", "02 Dec 2026", "Online", "Completed"),
        new(4, "PAY-9084", "FV-2026-1205", "Areeba Shah", "8,000", "06 Dec 2026", "Cash", "Partial"),
        new(5, "PAY-9085", "FV-2026-1206", "Hira Malik", "16,300", "01 Dec 2026", "Bank Transfer", "Completed"),
        new(6, "PAY-9070", "FV-2026-1101", "Ahmed Raza", "15,500", "04 Nov 2026", "Online", "Completed"),
        new(7, "PAY-9055", "FV-2026-1001", "Ahmed Raza", "15,500", "03 Oct 2026", "Bank Transfer", "Completed"),
        new(8, "PAY-9086", "FV-2026-1208", "Laiba Aslam", "10,500", "20 Dec 2026", "Cash", "Completed"),
        new(9, "PAY-9087", "FV-2026-1209", "Hassan Iqbal", "12,500", "19 Dec 2026", "Online", "Completed"),
        new(10, "PAY-9088", "FV-2026-1210", "Daniyal Ahmed", "12,500", "18 Dec 2026", "Cash", "Completed")
    ];

    public static readonly List<StudentAttendanceItem> StudentAttendance =
    [
        new(1, "21 Dec 2026", "Ahmed Raza", "Grade 8", "A", "Present", "08:05"),
        new(2, "21 Dec 2026", "Fatima Noor", "Grade 8", "A", "Present", "07:58"),
        new(3, "21 Dec 2026", "Zain Ali", "Grade 8", "A", "Late", "08:22"),
        new(4, "21 Dec 2026", "Maryam Khan", "Grade 8", "A", "Present", "08:01"),
        new(5, "21 Dec 2026", "Hassan Iqbal", "Grade 8", "B", "Absent", "-"),
        new(6, "20 Dec 2026", "Ahmed Raza", "Grade 8", "A", "Present", "07:55"),
        new(7, "19 Dec 2026", "Ahmed Raza", "Grade 8", "A", "Present", "08:00"),
        new(8, "18 Dec 2026", "Ahmed Raza", "Grade 8", "A", "Leave", "-"),
        new(9, "17 Dec 2026", "Ahmed Raza", "Grade 8", "A", "Present", "07:59"),
        new(10, "21 Dec 2026", "Areeba Shah", "Grade 9", "A", "Present", "08:03"),
        new(11, "21 Dec 2026", "Hira Malik", "Grade 10", "A", "Present", "07:50"),
        new(12, "21 Dec 2026", "Ibrahim Sheikh", "Grade 7", "A", "Present", "08:07")
    ];

    public static readonly List<StaffAttendanceItem> StaffAttendance =
    [
        new(1, "21 Dec 2026", "Ayesha Khan", "Teaching", "Present", "07:40"),
        new(2, "21 Dec 2026", "Bilal Hussain", "Teaching", "Present", "07:45"),
        new(3, "21 Dec 2026", "Hina Rauf", "Teaching", "Late", "08:12"),
        new(4, "21 Dec 2026", "Naveed Akhtar", "Accounts", "Present", "08:00"),
        new(5, "21 Dec 2026", "Saima Javed", "Library", "Present", "07:55"),
        new(6, "21 Dec 2026", "Usman Tariq", "Teaching", "Leave", "-"),
        new(7, "20 Dec 2026", "Ayesha Khan", "Teaching", "Present", "07:42"),
        new(8, "21 Dec 2026", "Imran Qureshi", "Administration", "Present", "07:30")
    ];

    public static readonly List<ExamItem> Exams =
    [
        new(1, "Mid Term Examination", "2026-2027", "Grade 8", "10 Jan 2027", "22 Jan 2027", "Scheduled"),
        new(2, "Mid Term Examination", "2026-2027", "Grade 9", "10 Jan 2027", "22 Jan 2027", "Scheduled"),
        new(3, "First Term Examination", "2026-2027", "Grade 8", "12 Sep 2026", "24 Sep 2026", "Completed"),
        new(4, "First Term Examination", "2026-2027", "Grade 10", "12 Sep 2026", "26 Sep 2026", "Completed")
    ];

    public static readonly List<ExamSubjectItem> ExamSubjects =
    [
        new(1, "Mid Term Examination", "English", "Grade 8", "10 Jan 2027", "09:00 - 12:00", "100"),
        new(2, "Mid Term Examination", "Mathematics", "Grade 8", "12 Jan 2027", "09:00 - 12:00", "100"),
        new(3, "Mid Term Examination", "Science", "Grade 8", "14 Jan 2027", "09:00 - 12:00", "100"),
        new(4, "Mid Term Examination", "Urdu", "Grade 8", "16 Jan 2027", "09:00 - 11:30", "100"),
        new(5, "Mid Term Examination", "Computer Science", "Grade 8", "18 Jan 2027", "09:00 - 11:00", "75"),
        new(6, "First Term Examination", "English", "Grade 8", "12 Sep 2026", "09:00 - 12:00", "100"),
        new(7, "First Term Examination", "Mathematics", "Grade 8", "14 Sep 2026", "09:00 - 12:00", "100"),
        new(8, "First Term Examination", "Science", "Grade 8", "16 Sep 2026", "09:00 - 12:00", "100")
    ];

    public static readonly List<ExamResultItem> ExamResults =
    [
        new(1, "Ahmed Raza", "First Term Examination", "English", 86, 100, "A", "Pass"),
        new(2, "Ahmed Raza", "First Term Examination", "Mathematics", 91, 100, "A+", "Pass"),
        new(3, "Ahmed Raza", "First Term Examination", "Science", 84, 100, "A", "Pass"),
        new(4, "Fatima Noor", "First Term Examination", "English", 93, 100, "A+", "Pass"),
        new(5, "Zain Ali", "First Term Examination", "Mathematics", 72, 100, "B", "Pass"),
        new(6, "Maryam Khan", "First Term Examination", "Science", 88, 100, "A", "Pass"),
        new(7, "Areeba Shah", "First Term Examination", "English", 79, 100, "B+", "Pass"),
        new(8, "Hira Malik", "First Term Examination", "Physics", 90, 100, "A+", "Pass"),
        new(9, "Ahmed Raza", "First Term Examination", "Urdu", 81, 100, "A", "Pass"),
        new(10, "Ahmed Raza", "First Term Examination", "Computer Science", 70, 75, "A", "Pass"),
        new(11, "Hassan Iqbal", "First Term Examination", "Mathematics", 64, 100, "C", "Pass"),
        new(12, "Omar Farooq", "First Term Examination", "Science", 58, 100, "D", "Pass")
    ];

    public static readonly List<TimetableItem> Timetables =
    [
        new(1, "Grade 8-A Morning", "Grade 8", "A", "2026-2027", "Main Campus", "Active"),
        new(2, "Grade 8-B Morning", "Grade 8", "B", "2026-2027", "Main Campus", "Active"),
        new(3, "Grade 9-A Morning", "Grade 9", "A", "2026-2027", "Main Campus", "Active"),
        new(4, "Grade 10-A Morning", "Grade 10", "A", "2026-2027", "Main Campus", "Active"),
        new(5, "Grade 7-A Morning", "Grade 7", "A", "2026-2027", "Main Campus", "Active"),
        new(6, "Grade 6-A Morning", "Grade 6", "A", "2026-2027", "Main Campus", "Active")
    ];

    public static readonly List<TimetablePeriodItem> TimetablePeriods =
    [
        new(1, "Period 1", "08:00", "08:45", "Monday", "Grade 8-A", "English", "Ayesha Khan"),
        new(2, "Period 2", "08:45", "09:30", "Monday", "Grade 8-A", "Mathematics", "Bilal Hussain"),
        new(3, "Period 3", "09:45", "10:30", "Monday", "Grade 8-A", "Science", "Hina Rauf"),
        new(4, "Period 4", "10:30", "11:15", "Monday", "Grade 8-A", "Urdu", "Kamran Ali"),
        new(5, "Period 5", "11:30", "12:15", "Monday", "Grade 8-A", "Computer Science", "Usman Tariq"),
        new(6, "Period 1", "08:00", "08:45", "Tuesday", "Grade 8-A", "Mathematics", "Bilal Hussain"),
        new(7, "Period 2", "08:45", "09:30", "Tuesday", "Grade 8-A", "English", "Ayesha Khan"),
        new(8, "Period 1", "08:00", "08:45", "Monday", "Grade 9-A", "Pakistan Studies", "Rabia Noor")
    ];

    public static readonly List<AnnouncementItem> Announcements =
    [
        new(1, "Winter Break Schedule", "School will remain closed from 25 Dec 2026 to 01 Jan 2027.", "All", "22 Dec 2026", "Published"),
        new(2, "Mid Term Date Sheet", "Mid term examinations begin on 10 Jan 2027. Date sheet is now available.", "Students", "20 Dec 2026", "Published"),
        new(3, "Parent Teacher Meeting", "PTM for Grades 6-10 will be held on 28 Dec 2026.", "Parents", "18 Dec 2026", "Published"),
        new(4, "Staff Meeting", "Monthly academic review meeting on 23 Dec 2026 at 01:30 PM.", "Staff", "17 Dec 2026", "Published"),
        new(5, "Science Exhibition", "Students of Grades 8-10 are invited to submit project proposals.", "Students", "15 Dec 2026", "Published"),
        new(6, "Fee Reminder", "December fee vouchers are due by 05 Dec 2026. Late fee applies afterwards.", "Parents", "01 Dec 2026", "Published")
    ];

    public static readonly List<NotificationItem> Notifications =
    [
        new(1, "Fee voucher generated", "December voucher FV-2026-1203 is unpaid.", "Zain Ali", "05 Dec 2026", "Unread"),
        new(2, "Attendance marked", "Grade 8-A attendance has been submitted.", "Ayesha Khan", "21 Dec 2026", "Read"),
        new(3, "Exam schedule published", "Mid term date sheet is now available.", "Students", "20 Dec 2026", "Unread"),
        new(4, "Admission received", "New admission ADM-2026-058 is pending review.", "Admin", "21 Dec 2026", "Unread"),
        new(5, "Book due reminder", "Library book Return is due on 24 Dec 2026.", "Ahmed Raza", "19 Dec 2026", "Unread"),
        new(6, "Payment received", "Payment PAY-9081 of PKR 15,500 was recorded.", "Accounts", "03 Dec 2026", "Read"),
        new(7, "Result published", "First term results are available for Grade 8.", "Students", "02 Oct 2026", "Read"),
        new(8, "Transport delay", "Route 3 bus will arrive 15 minutes late today.", "Parents", "21 Dec 2026", "Unread")
    ];

    public static readonly List<TransportItem> Transport =
    [
        new(1, "Route 1", "Gulberg - Main Campus", "LEA-2211", "Shahid Mehmood", 32, "Active"),
        new(2, "Route 2", "DHA - Main Campus", "LEA-3344", "Nadeem Akram", 28, "Active"),
        new(3, "Route 3", "Johar Town - Main Campus", "LEA-4455", "Asif Riaz", 30, "Active"),
        new(4, "Route 4", "Model Town - Junior Campus", "LEA-5566", "Waqas Ahmed", 24, "Active"),
        new(5, "Route 5", "Bahria Town - Main Campus", "LEA-6677", "Javed Iqbal", 26, "Maintenance")
    ];

    public static readonly List<LibraryBookItem> LibraryBooks =
    [
        new(1, "BK-1001", "Oxford English Grammar", "John Eastwood", "English", 12, 8, "Available"),
        new(2, "BK-1002", "Secondary Mathematics", "Oxford Press", "Mathematics", 10, 6, "Available"),
        new(3, "BK-1003", "Concise Physics", "Nelkon Parker", "Science", 8, 3, "Available"),
        new(4, "BK-1004", "Pakistan Studies", "Ikram Rabbani", "Social Studies", 15, 11, "Available"),
        new(5, "BK-1005", "Pride and Prejudice", "Jane Austen", "Literature", 6, 1, "Low Stock"),
        new(6, "BK-1006", "Introduction to Computing", "PTB", "Computer", 9, 5, "Available"),
        new(7, "BK-1007", "Urdu Grammar", "PTB", "Urdu", 14, 10, "Available"),
        new(8, "BK-1008", "A Short History of Islam", "Various", "Islamiat", 7, 4, "Available"),
        new(9, "BK-1009", "Chemistry Essentials", "Cambridge", "Science", 8, 0, "Issued Out"),
        new(10, "BK-1010", "World Atlas", "Oxford", "Reference", 4, 4, "Available")
    ];

    public static readonly List<BookIssueItem> BookIssues =
    [
        new(1, "ISS-501", "Oxford English Grammar", "Ahmed Raza", "10 Dec 2026", "24 Dec 2026", "Issued"),
        new(2, "ISS-502", "Secondary Mathematics", "Fatima Noor", "08 Dec 2026", "22 Dec 2026", "Issued"),
        new(3, "ISS-503", "Pride and Prejudice", "Maryam Khan", "01 Dec 2026", "15 Dec 2026", "Overdue"),
        new(4, "ISS-504", "Pakistan Studies", "Areeba Shah", "12 Dec 2026", "26 Dec 2026", "Issued"),
        new(5, "ISS-490", "Concise Physics", "Hira Malik", "20 Nov 2026", "04 Dec 2026", "Returned"),
        new(6, "ISS-505", "Introduction to Computing", "Zain Ali", "14 Dec 2026", "28 Dec 2026", "Issued"),
        new(7, "ISS-506", "World Atlas", "Ibrahim Sheikh", "16 Dec 2026", "30 Dec 2026", "Issued"),
        new(8, "ISS-488", "Urdu Grammar", "Laiba Aslam", "18 Nov 2026", "02 Dec 2026", "Returned")
    ];

    public static readonly List<ExpenseItem> Expenses =
    [
        new(1, "EXP-301", "Electricity Bill", "Utilities", "86,400", "10 Dec 2026", "Paid"),
        new(2, "EXP-302", "Science Lab Supplies", "Academics", "24,750", "12 Dec 2026", "Paid"),
        new(3, "EXP-303", "Bus Maintenance", "Transport", "18,200", "14 Dec 2026", "Paid"),
        new(4, "EXP-304", "Library New Arrivals", "Library", "32,000", "16 Dec 2026", "Pending"),
        new(5, "EXP-305", "Staff Tea & Hospitality", "Administration", "7,850", "18 Dec 2026", "Paid"),
        new(6, "EXP-306", "Internet Charges", "Utilities", "12,500", "05 Dec 2026", "Paid"),
        new(7, "EXP-307", "Exam Printing", "Examination", "9,600", "20 Dec 2026", "Pending"),
        new(8, "EXP-308", "Furniture Repair", "Maintenance", "15,300", "21 Dec 2026", "Pending")
    ];

    public static readonly int[] MonthlyFeeCollection = [820000, 910000, 875000, 960000, 1020000, 990000, 1045000, 1010000, 1080000, 1125000, 1090000, 1185000];
    public static readonly string[] MonthLabels = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
    public static readonly int[] AttendancePresent = [92, 90, 94, 91, 93, 89, 95];
    public static readonly int[] AttendanceAbsent = [5, 6, 4, 6, 4, 8, 3];
    public static readonly int[] AttendanceLate = [3, 4, 2, 3, 3, 3, 2];
    public static readonly string[] WeekDays = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];
    public static readonly int[] EnrollmentByClass = [64, 61, 58, 54, 52, 48, 46];
    public static readonly string[] EnrollmentLabels = ["Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10", "Grade 4", "Grade 5"];
}

public record SchoolItem(int Id, string Name, string Code, string City, string Phone, string Email, string Status);
public record BranchItem(int Id, string Name, string School, string Address, string Head, string Phone, string Status);
public record SessionItem(int Id, string Name, string StartDate, string EndDate, string Status);
public record ClassItem(int Id, string Name, string Branch, string Session, int Sections, int Students, string Status);
public record SectionItem(int Id, string Name, string ClassName, string Branch, string ClassTeacher, int Students, string Status);
public record SubjectItem(int Id, string Name, string Code, string ClassName, string Teacher, string Type, string Status);
public record UserItem(int Id, string Username, string FullName, string Role, string Email, string Phone, string Status);
public record RoleItem(int Id, string Name, string Description, int Users, string Status);
public record UserRoleItem(int Id, string Username, string Role, string Branch, string AssignedOn, string Status);
public record EmployeeItem(int Id, string Code, string Name, string Department, string Designation, string Subject, string Phone, string Status);
public record DepartmentItem(int Id, string Name, string Code, string Head, int Staff, string Status);
public record DesignationItem(int Id, string Name, string Department, string Description, string Status);
public record StudentItem(int Id, string AdmissionNo, string Name, string ClassName, string Section, string Gender, string DateOfBirth, string Guardian, string Status);
public record GuardianItem(int Id, string Name, string Relation, string Student, string Phone, string Email, string Address);
public record StudentGuardianItem(int Id, string Student, string Guardian, string Relation, string Primary, string Phone);
public record AdmissionItem(int Id, string ApplicationNo, string Applicant, string ClassName, string AppliedOn, string Campus, string Status);
public record EnrollmentItem(int Id, string AdmissionNo, string Student, string Session, string ClassName, string Section, string EnrolledOn, string Status);
public record FeeCategoryItem(int Id, string Name, string Description, string Frequency, string Status);
public record FeeStructureItem(int Id, string ClassName, string Category, string Session, string Amount, string Frequency, string Status);
public record StudentFeeItem(int Id, string Student, string ClassName, string Category, string Period, string Amount, string Status);
public record FeeVoucherItem(int Id, string VoucherNo, string Student, string Period, string Amount, string DueDate, string Status);
public record FeePaymentItem(int Id, string ReceiptNo, string VoucherNo, string Student, string Amount, string PaidOn, string Method, string Status);
public record StudentAttendanceItem(int Id, string Date, string Student, string ClassName, string Section, string Status, string TimeIn);
public record StaffAttendanceItem(int Id, string Date, string Employee, string Department, string Status, string TimeIn);
public record ExamItem(int Id, string Name, string Session, string ClassName, string StartDate, string EndDate, string Status);
public record ExamSubjectItem(int Id, string Exam, string Subject, string ClassName, string Date, string Time, string MaxMarks);
public record ExamResultItem(int Id, string Student, string Exam, string Subject, int Obtained, int MaxMarks, string Grade, string Status);
public record TimetableItem(int Id, string Name, string ClassName, string Section, string Session, string Campus, string Status);
public record TimetablePeriodItem(int Id, string Period, string StartTime, string EndTime, string Day, string ClassSection, string Subject, string Teacher);
public record AnnouncementItem(int Id, string Title, string Message, string Audience, string PublishedOn, string Status);
public record NotificationItem(int Id, string Title, string Message, string Recipient, string CreatedOn, string Status);
public record TransportItem(int Id, string Route, string Coverage, string VehicleNo, string Driver, int Students, string Status);
public record LibraryBookItem(int Id, string AccessionNo, string Title, string Author, string Category, int Copies, int Available, string Status);
public record BookIssueItem(int Id, string IssueNo, string Book, string Student, string IssuedOn, string DueDate, string Status);
public record ExpenseItem(int Id, string VoucherNo, string Title, string Category, string Amount, string Date, string Status);
