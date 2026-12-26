namespace SchoolMS.Data;

public sealed class SchemaColumn
{
    public required string Name { get; init; }
    public required string Label { get; init; }
    public required string SqlType { get; init; }
    public required string ClrKind { get; init; }
    public bool IsNullable { get; init; }
    public bool IsIdentity { get; init; }
    public bool IsComputed { get; init; }
    public bool IsPrimaryKey { get; init; }
    public int? MaxLength { get; init; }
    public string? FkTable { get; init; }
    public string? FkColumn { get; init; }
    public string[] Options { get; init; } = [];
    public string[] OptionLabels { get; init; } = [];
    public bool HideOnForm { get; init; }
    public bool IsPassword { get; init; }
    public bool ShowOnList { get; init; }
}

public sealed class SchemaReference
{
    public required string Table { get; init; }
    public required string Column { get; init; }
}

public sealed class SchemaTable
{
    public required string Name { get; init; }
    public required string Title { get; init; }
    public required string Singular { get; init; }
    public required string[] PrimaryKeys { get; init; }
    public required SchemaColumn[] Columns { get; init; }
    public SchemaReference[] ReferencedBy { get; init; } = [];
    public required string DisplaySql { get; init; }
    public bool ReadOnly { get; init; }
    public bool CompositeKey => PrimaryKeys.Length > 1;
    public SchemaColumn Column(string name) => Columns.First(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
}

public static class SchemaCatalog
{
    public static readonly SchemaTable[] Tables =
    [
        new SchemaTable
        {
            Name = "AcademicSessions",
            Title = "Academic Sessions",
            Singular = "Academic Session",
            PrimaryKeys = ["SessionID"],
            DisplaySql = "x.Name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "Admissions", Column = "SessionID" }, new SchemaReference { Table = "FeeStructures", Column = "SessionID" }, new SchemaReference { Table = "Sections", Column = "SessionID" }, new SchemaReference { Table = "Terms", Column = "SessionID" }],
            Columns =
            [
                new SchemaColumn { Name = "SessionID", Label = "Session ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "InstitutionID", Label = "Institution ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Institutions", FkColumn = "InstitutionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 50, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "StartDate", Label = "Start Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "EndDate", Label = "End Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Admissions",
            Title = "Admissions",
            Singular = "Admission",
            PrimaryKeys = ["AdmissionID"],
            DisplaySql = "CAST(x.[AdmissionID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "AdmissionID", Label = "Admission ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PersonID", Label = "Person ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Persons", FkColumn = "PersonID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ProgramID", Label = "Program ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Programs", FkColumn = "ProgramID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "SessionID", Label = "Session ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "AcademicSessions", FkColumn = "SessionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ApplicationDate", Label = "Application Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Status", Label = "Status", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["Rejected", "Approved", "Pending"], OptionLabels = ["Rejected", "Approved", "Pending"], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Assignments",
            Title = "Assignments",
            Singular = "Assignment",
            PrimaryKeys = ["AssignmentID"],
            DisplaySql = "x.Title",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "AssignmentSubmissions", Column = "AssignmentID" }],
            Columns =
            [
                new SchemaColumn { Name = "AssignmentID", Label = "Assignment ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "OfferingID", Label = "Offering ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "CourseOfferings", FkColumn = "OfferingID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Title", Label = "Title", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 200, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Description", Label = "Description", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "DueDate", Label = "Due Date", SqlType = "datetime2", ClrKind = "datetime", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "TotalMarks", Label = "Total Marks", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "AssignmentSubmissions",
            Title = "Assignment Submissions",
            Singular = "Assignment Submission",
            PrimaryKeys = ["SubmissionID"],
            DisplaySql = "CAST(x.[SubmissionID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "SubmissionID", Label = "Submission ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "AssignmentID", Label = "Assignment ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Assignments", FkColumn = "AssignmentID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "StudentCourseID", Label = "Student Course ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "StudentCourses", FkColumn = "StudentCourseID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "SubmittedAt", Label = "Submitted At", SqlType = "datetime2", ClrKind = "datetime", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "FilePath", Label = "File Path", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 300, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "ObtainedMarks", Label = "Obtained Marks", SqlType = "decimal", ClrKind = "decimal", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "AuditLogs",
            Title = "Audit Logs",
            Singular = "Audit Log",
            PrimaryKeys = ["AuditID"],
            DisplaySql = "CAST(x.[AuditID] AS nvarchar(30))",
            ReadOnly = true,
            Columns =
            [
                new SchemaColumn { Name = "AuditID", Label = "Audit ID", SqlType = "bigint", ClrKind = "long", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "UserID", Label = "User ID", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Users", FkColumn = "UserID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "TableName", Label = "Table Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 128, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "RecordID", Label = "Record ID", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 50, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Action", Label = "Action", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 10, FkTable = null, FkColumn = null, Options = ["Delete", "Update", "Insert"], OptionLabels = ["Delete", "Update", "Insert"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Details", Label = "Details", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "CreatedAt", Label = "Created At", SqlType = "datetime2", ClrKind = "datetime", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "BookCopies",
            Title = "Book Copies",
            Singular = "Book Copy",
            PrimaryKeys = ["CopyID"],
            DisplaySql = "x.Barcode",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "BookLoans", Column = "CopyID" }],
            Columns =
            [
                new SchemaColumn { Name = "CopyID", Label = "Copy ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "BookID", Label = "Book ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Books", FkColumn = "BookID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CampusID", Label = "Campus ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Campuses", FkColumn = "CampusID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Barcode", Label = "Barcode", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 50, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "BookLoans",
            Title = "Book Loans",
            Singular = "Book Loan",
            PrimaryKeys = ["LoanID"],
            DisplaySql = "CAST(x.[LoanID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "LoanID", Label = "Loan ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CopyID", Label = "Copy ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "BookCopies", FkColumn = "CopyID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PersonID", Label = "Person ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Persons", FkColumn = "PersonID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "IssueDate", Label = "Issue Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "DueDate", Label = "Due Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ReturnDate", Label = "Return Date", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "FineAmount", Label = "Fine Amount", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Books",
            Title = "Books",
            Singular = "Book",
            PrimaryKeys = ["BookID"],
            DisplaySql = "x.Title",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "BookCopies", Column = "BookID" }],
            Columns =
            [
                new SchemaColumn { Name = "BookID", Label = "Book ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ISBN", Label = "ISBN", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Title", Label = "Title", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 250, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Author", Label = "Author", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 200, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Publisher", Label = "Publisher", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 200, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Campuses",
            Title = "Campuses",
            Singular = "Campus",
            PrimaryKeys = ["CampusID"],
            DisplaySql = "x.Name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "BookCopies", Column = "CampusID" }, new SchemaReference { Table = "Departments", Column = "CampusID" }, new SchemaReference { Table = "Hostels", Column = "CampusID" }, new SchemaReference { Table = "Notices", Column = "CampusID" }, new SchemaReference { Table = "Rooms", Column = "CampusID" }, new SchemaReference { Table = "Staff", Column = "CampusID" }, new SchemaReference { Table = "Vehicles", Column = "CampusID" }],
            Columns =
            [
                new SchemaColumn { Name = "CampusID", Label = "Campus ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "InstitutionID", Label = "Institution ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Institutions", FkColumn = "InstitutionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 150, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Address", Label = "Address", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 300, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "City", Label = "City", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Phone", Label = "Phone", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "IsActive", Label = "Is Active", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "ClassSchedules",
            Title = "Class Schedules",
            Singular = "Class Schedule",
            PrimaryKeys = ["ScheduleID"],
            DisplaySql = "CAST(x.[ScheduleID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "ScheduleID", Label = "Schedule ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "OfferingID", Label = "Offering ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "CourseOfferings", FkColumn = "OfferingID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "RoomID", Label = "Room ID", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Rooms", FkColumn = "RoomID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "DayOfWeek", Label = "Day Of Week", SqlType = "tinyint", ClrKind = "byte", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = ["1", "2", "3", "4", "5", "6", "7"], OptionLabels = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "StartTime", Label = "Start Time", SqlType = "time", ClrKind = "time", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "EndTime", Label = "End Time", SqlType = "time", ClrKind = "time", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "CourseOfferings",
            Title = "Course Offerings",
            Singular = "Course Offering",
            PrimaryKeys = ["OfferingID"],
            DisplaySql = "CAST(x.OfferingID AS nvarchar(20))",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "Assignments", Column = "OfferingID" }, new SchemaReference { Table = "ClassSchedules", Column = "OfferingID" }, new SchemaReference { Table = "ExamSchedules", Column = "OfferingID" }, new SchemaReference { Table = "StudentCourses", Column = "OfferingID" }],
            Columns =
            [
                new SchemaColumn { Name = "OfferingID", Label = "Offering ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "TermID", Label = "Term ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Terms", FkColumn = "TermID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CourseID", Label = "Course ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Courses", FkColumn = "CourseID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "SectionID", Label = "Section ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Sections", FkColumn = "SectionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "TeacherID", Label = "Teacher ID", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Staff", FkColumn = "StaffID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Courses",
            Title = "Courses",
            Singular = "Course",
            PrimaryKeys = ["CourseID"],
            DisplaySql = "x.Code + N' · ' + x.Title",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "CourseOfferings", Column = "CourseID" }, new SchemaReference { Table = "ProgramCourses", Column = "CourseID" }],
            Columns =
            [
                new SchemaColumn { Name = "CourseID", Label = "Course ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "InstitutionID", Label = "Institution ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Institutions", FkColumn = "InstitutionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Code", Label = "Code", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Title", Label = "Title", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 150, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CreditHours", Label = "Credit Hours", SqlType = "decimal", ClrKind = "decimal", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Departments",
            Title = "Departments",
            Singular = "Department",
            PrimaryKeys = ["DepartmentID"],
            DisplaySql = "x.Name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "Programs", Column = "DepartmentID" }, new SchemaReference { Table = "Staff", Column = "DepartmentID" }],
            Columns =
            [
                new SchemaColumn { Name = "DepartmentID", Label = "Department ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CampusID", Label = "Campus ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Campuses", FkColumn = "CampusID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 150, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Enrollments",
            Title = "Enrollments",
            Singular = "Enrollment",
            PrimaryKeys = ["EnrollmentID"],
            DisplaySql = "CAST(x.EnrollmentID AS nvarchar(20))",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "FeeInvoices", Column = "EnrollmentID" }, new SchemaReference { Table = "StudentCourses", Column = "EnrollmentID" }],
            Columns =
            [
                new SchemaColumn { Name = "EnrollmentID", Label = "Enrollment ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "StudentID", Label = "Student ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Students", FkColumn = "StudentID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "SectionID", Label = "Section ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Sections", FkColumn = "SectionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "RollNo", Label = "Roll No", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "EnrollDate", Label = "Enroll Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Status", Label = "Status", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["Withdrawn", "Repeated", "Promoted", "Enrolled"], OptionLabels = ["Withdrawn", "Repeated", "Promoted", "Enrolled"], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "ExamResults",
            Title = "Exam Results",
            Singular = "Exam Result",
            PrimaryKeys = ["ResultID"],
            DisplaySql = "CAST(x.[ResultID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "ResultID", Label = "Result ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ExamScheduleID", Label = "Exam Schedule ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "ExamSchedules", FkColumn = "ExamScheduleID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "StudentCourseID", Label = "Student Course ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "StudentCourses", FkColumn = "StudentCourseID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ObtainedMarks", Label = "Obtained Marks", SqlType = "decimal", ClrKind = "decimal", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "IsAbsent", Label = "Is Absent", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Exams",
            Title = "Exams",
            Singular = "Exam",
            PrimaryKeys = ["ExamID"],
            DisplaySql = "x.Name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "ExamSchedules", Column = "ExamID" }],
            Columns =
            [
                new SchemaColumn { Name = "ExamID", Label = "Exam ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "TermID", Label = "Term ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Terms", FkColumn = "TermID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "GradingScaleID", Label = "Grading Scale ID", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "GradingScales", FkColumn = "GradingScaleID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "ExamSchedules",
            Title = "Exam Schedules",
            Singular = "Exam Schedule",
            PrimaryKeys = ["ExamScheduleID"],
            DisplaySql = "CAST(x.ExamScheduleID AS nvarchar(20))",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "ExamResults", Column = "ExamScheduleID" }],
            Columns =
            [
                new SchemaColumn { Name = "ExamScheduleID", Label = "Exam Schedule ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ExamID", Label = "Exam ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Exams", FkColumn = "ExamID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "OfferingID", Label = "Offering ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "CourseOfferings", FkColumn = "OfferingID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "RoomID", Label = "Room ID", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Rooms", FkColumn = "RoomID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ExamDateTime", Label = "Exam Date Time", SqlType = "datetime2", ClrKind = "datetime", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "TotalMarks", Label = "Total Marks", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PassingMarks", Label = "Passing Marks", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "FeeInvoiceItems",
            Title = "Fee Invoice Items",
            Singular = "Fee Invoice Item",
            PrimaryKeys = ["InvoiceItemID"],
            DisplaySql = "CAST(x.[InvoiceItemID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "InvoiceItemID", Label = "Invoice Item ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "InvoiceID", Label = "Invoice ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "FeeInvoices", FkColumn = "InvoiceID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "FeeTypeID", Label = "Fee Type ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "FeeTypes", FkColumn = "FeeTypeID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Amount", Label = "Amount", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Discount", Label = "Discount", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "FeeInvoices",
            Title = "Fee Invoices",
            Singular = "Fee Invoice",
            PrimaryKeys = ["InvoiceID"],
            DisplaySql = "x.InvoiceNo",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "FeeInvoiceItems", Column = "InvoiceID" }, new SchemaReference { Table = "Payments", Column = "InvoiceID" }],
            Columns =
            [
                new SchemaColumn { Name = "InvoiceID", Label = "Invoice ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "EnrollmentID", Label = "Enrollment ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Enrollments", FkColumn = "EnrollmentID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "InvoiceNo", Label = "Invoice No", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "IssueDate", Label = "Issue Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "DueDate", Label = "Due Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Status", Label = "Status", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["Cancelled", "Paid", "Partial", "Unpaid"], OptionLabels = ["Cancelled", "Paid", "Partial", "Unpaid"], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "FeeStructures",
            Title = "Fee Structures",
            Singular = "Fee Structure",
            PrimaryKeys = ["FeeStructureID"],
            DisplaySql = "CAST(x.[FeeStructureID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "FeeStructureID", Label = "Fee Structure ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "SessionID", Label = "Session ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "AcademicSessions", FkColumn = "SessionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "LevelID", Label = "Level ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "ProgramLevels", FkColumn = "LevelID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "FeeTypeID", Label = "Fee Type ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "FeeTypes", FkColumn = "FeeTypeID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Amount", Label = "Amount", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Frequency", Label = "Frequency", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["Annual", "Term", "Monthly", "OneTime"], OptionLabels = ["Annual", "Term", "Monthly", "OneTime"], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "FeeTypes",
            Title = "Fee Types",
            Singular = "Fee Type",
            PrimaryKeys = ["FeeTypeID"],
            DisplaySql = "x.Name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "FeeInvoiceItems", Column = "FeeTypeID" }, new SchemaReference { Table = "FeeStructures", Column = "FeeTypeID" }],
            Columns =
            [
                new SchemaColumn { Name = "FeeTypeID", Label = "Fee Type ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "InstitutionID", Label = "Institution ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Institutions", FkColumn = "InstitutionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "GradingScaleDetails",
            Title = "Grading Scale Details",
            Singular = "Grading Scale Detail",
            PrimaryKeys = ["DetailID"],
            DisplaySql = "CAST(x.[DetailID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "DetailID", Label = "Detail ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "GradingScaleID", Label = "Grading Scale ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "GradingScales", FkColumn = "GradingScaleID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Grade", Label = "Grade", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 5, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "MinPercent", Label = "Min Percent", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "MaxPercent", Label = "Max Percent", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "GradePoint", Label = "Grade Point", SqlType = "decimal", ClrKind = "decimal", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "GradingScales",
            Title = "Grading Scales",
            Singular = "Grading Scale",
            PrimaryKeys = ["GradingScaleID"],
            DisplaySql = "x.Name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "Exams", Column = "GradingScaleID" }, new SchemaReference { Table = "GradingScaleDetails", Column = "GradingScaleID" }],
            Columns =
            [
                new SchemaColumn { Name = "GradingScaleID", Label = "Grading Scale ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "InstitutionID", Label = "Institution ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Institutions", FkColumn = "InstitutionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Guardians",
            Title = "Guardians",
            Singular = "Guardian",
            PrimaryKeys = ["GuardianID"],
            DisplaySql = "CAST(x.GuardianID AS nvarchar(20))",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "StudentGuardians", Column = "GuardianID" }],
            Columns =
            [
                new SchemaColumn { Name = "GuardianID", Label = "Guardian ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PersonID", Label = "Person ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Persons", FkColumn = "PersonID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Occupation", Label = "Occupation", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "HostelAllocations",
            Title = "Hostel Allocations",
            Singular = "Hostel Allocation",
            PrimaryKeys = ["AllocationID"],
            DisplaySql = "CAST(x.[AllocationID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "AllocationID", Label = "Allocation ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "HostelID", Label = "Hostel ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Hostels", FkColumn = "HostelID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "StudentID", Label = "Student ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Students", FkColumn = "StudentID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "RoomNo", Label = "Room No", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "BedNo", Label = "Bed No", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 10, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "StartDate", Label = "Start Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "EndDate", Label = "End Date", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Hostels",
            Title = "Hostels",
            Singular = "Hostel",
            PrimaryKeys = ["HostelID"],
            DisplaySql = "x.Name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "HostelAllocations", Column = "HostelID" }],
            Columns =
            [
                new SchemaColumn { Name = "HostelID", Label = "Hostel ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CampusID", Label = "Campus ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Campuses", FkColumn = "CampusID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 150, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Institutions",
            Title = "Institutions",
            Singular = "Institution",
            PrimaryKeys = ["InstitutionID"],
            DisplaySql = "LTRIM(RTRIM(ISNULL(x.Name,N'') + N' (' + ISNULL(x.Code,N'') + N')'))",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "AcademicSessions", Column = "InstitutionID" }, new SchemaReference { Table = "Campuses", Column = "InstitutionID" }, new SchemaReference { Table = "Courses", Column = "InstitutionID" }, new SchemaReference { Table = "FeeTypes", Column = "InstitutionID" }, new SchemaReference { Table = "GradingScales", Column = "InstitutionID" }, new SchemaReference { Table = "Institutions", Column = "ParentInstitutionID" }, new SchemaReference { Table = "Notices", Column = "InstitutionID" }, new SchemaReference { Table = "Students", Column = "InstitutionID" }, new SchemaReference { Table = "UserRoles", Column = "InstitutionID" }],
            Columns =
            [
                new SchemaColumn { Name = "InstitutionID", Label = "Institution ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "InstitutionTypeID", Label = "Institution Type ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "InstitutionTypes", FkColumn = "InstitutionTypeID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ParentInstitutionID", Label = "Parent Institution ID", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Institutions", FkColumn = "InstitutionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Code", Label = "Code", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 200, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Email", Label = "Email", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 150, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Phone", Label = "Phone", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "IsActive", Label = "Is Active", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "CreatedAt", Label = "Created At", SqlType = "datetime2", ClrKind = "datetime", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = false },
            ]
        },
        new SchemaTable
        {
            Name = "InstitutionTypes",
            Title = "Institution Types",
            Singular = "Institution Type",
            PrimaryKeys = ["InstitutionTypeID"],
            DisplaySql = "x.TypeName",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "Institutions", Column = "InstitutionTypeID" }],
            Columns =
            [
                new SchemaColumn { Name = "InstitutionTypeID", Label = "Institution Type ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "TypeName", Label = "Type Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 50, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "LeaveRequests",
            Title = "Leave Requests",
            Singular = "Leave Request",
            PrimaryKeys = ["LeaveID"],
            DisplaySql = "CAST(x.[LeaveID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "LeaveID", Label = "Leave ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PersonID", Label = "Person ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Persons", FkColumn = "PersonID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "FromDate", Label = "From Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ToDate", Label = "To Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Reason", Label = "Reason", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 500, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "Status", Label = "Status", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["Rejected", "Approved", "Pending"], OptionLabels = ["Rejected", "Approved", "Pending"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ApprovedBy", Label = "Approved By", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Users", FkColumn = "UserID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Notices",
            Title = "Notices",
            Singular = "Notice",
            PrimaryKeys = ["NoticeID"],
            DisplaySql = "CAST(x.[Title] AS nvarchar(300))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "NoticeID", Label = "Notice ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "InstitutionID", Label = "Institution ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Institutions", FkColumn = "InstitutionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CampusID", Label = "Campus ID", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Campuses", FkColumn = "CampusID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Title", Label = "Title", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 200, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Body", Label = "Body", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "PublishedAt", Label = "Published At", SqlType = "datetime2", ClrKind = "datetime", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CreatedBy", Label = "Created By", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Users", FkColumn = "UserID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Payments",
            Title = "Payments",
            Singular = "Payment",
            PrimaryKeys = ["PaymentID"],
            DisplaySql = "CAST(x.[PaymentID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "PaymentID", Label = "Payment ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "InvoiceID", Label = "Invoice ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "FeeInvoices", FkColumn = "InvoiceID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Amount", Label = "Amount", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PaymentDate", Label = "Payment Date", SqlType = "datetime2", ClrKind = "datetime", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Method", Label = "Method", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["Cheque", "Online", "Card", "Bank", "Cash"], OptionLabels = ["Cheque", "Online", "Card", "Bank", "Cash"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ReferenceNo", Label = "Reference No", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ReceivedBy", Label = "Received By", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Users", FkColumn = "UserID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Payroll",
            Title = "Payroll",
            Singular = "Payroll Record",
            PrimaryKeys = ["PayrollID"],
            DisplaySql = "CAST(x.[PayrollID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "PayrollID", Label = "Payroll ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "StaffID", Label = "Staff ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Staff", FkColumn = "StaffID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PayYear", Label = "Pay Year", SqlType = "smallint", ClrKind = "short", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PayMonth", Label = "Pay Month", SqlType = "tinyint", ClrKind = "byte", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = ["1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12"], OptionLabels = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "BasicSalary", Label = "Basic Salary", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Allowances", Label = "Allowances", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Deductions", Label = "Deductions", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "NetSalary", Label = "Net Salary", SqlType = "decimal", ClrKind = "decimal", IsNullable = true, IsIdentity = false, IsComputed = true, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PaidDate", Label = "Paid Date", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
            ]
        },
        new SchemaTable
        {
            Name = "Permissions",
            Title = "Permissions",
            Singular = "Permission",
            PrimaryKeys = ["PermissionID"],
            DisplaySql = "x.PermissionName",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "RolePermissions", Column = "PermissionID" }],
            Columns =
            [
                new SchemaColumn { Name = "PermissionID", Label = "Permission ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PermissionName", Label = "Permission Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Persons",
            Title = "Persons",
            Singular = "Person",
            PrimaryKeys = ["PersonID"],
            DisplaySql = "LTRIM(RTRIM(ISNULL(x.FirstName,N'') + N' ' + ISNULL(x.LastName,N'')))",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "Admissions", Column = "PersonID" }, new SchemaReference { Table = "BookLoans", Column = "PersonID" }, new SchemaReference { Table = "Guardians", Column = "PersonID" }, new SchemaReference { Table = "LeaveRequests", Column = "PersonID" }, new SchemaReference { Table = "Staff", Column = "PersonID" }, new SchemaReference { Table = "Students", Column = "PersonID" }, new SchemaReference { Table = "Users", Column = "PersonID" }],
            Columns =
            [
                new SchemaColumn { Name = "PersonID", Label = "Person ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "FirstName", Label = "First Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "LastName", Label = "Last Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Gender", Label = "Gender", SqlType = "char", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 1, FkTable = null, FkColumn = null, Options = ["O", "F", "M"], OptionLabels = ["Other", "Female", "Male"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "DateOfBirth", Label = "Date Of Birth", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "NationalID", Label = "National ID", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "Email", Label = "Email", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 150, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Phone", Label = "Phone", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Address", Label = "Address", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 300, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "PhotoPath", Label = "Photo Path", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 300, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "CreatedAt", Label = "Created At", SqlType = "datetime2", ClrKind = "datetime", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = false },
            ]
        },
        new SchemaTable
        {
            Name = "ProgramCourses",
            Title = "Program Courses",
            Singular = "Program Course",
            PrimaryKeys = ["LevelID", "CourseID"],
            DisplaySql = "CAST(x.[LevelID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "LevelID", Label = "Level ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = "ProgramLevels", FkColumn = "LevelID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CourseID", Label = "Course ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = "Courses", FkColumn = "CourseID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "IsElective", Label = "Is Elective", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "ProgramLevels",
            Title = "Program Levels",
            Singular = "Program Level",
            PrimaryKeys = ["LevelID"],
            DisplaySql = "x.Name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "FeeStructures", Column = "LevelID" }, new SchemaReference { Table = "ProgramCourses", Column = "LevelID" }, new SchemaReference { Table = "Sections", Column = "LevelID" }],
            Columns =
            [
                new SchemaColumn { Name = "LevelID", Label = "Level ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "ProgramID", Label = "Program ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Programs", FkColumn = "ProgramID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 50, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "SortOrder", Label = "Sort Order", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Programs",
            Title = "Programs",
            Singular = "Program",
            PrimaryKeys = ["ProgramID"],
            DisplaySql = "x.Name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "Admissions", Column = "ProgramID" }, new SchemaReference { Table = "ProgramLevels", Column = "ProgramID" }],
            Columns =
            [
                new SchemaColumn { Name = "ProgramID", Label = "Program ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "DepartmentID", Label = "Department ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Departments", FkColumn = "DepartmentID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 150, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "RolePermissions",
            Title = "Role Permissions",
            Singular = "Role Permission",
            PrimaryKeys = ["RoleID", "PermissionID"],
            DisplaySql = "CAST(x.[RoleID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "RoleID", Label = "Role ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = "Roles", FkColumn = "RoleID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PermissionID", Label = "Permission ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = "Permissions", FkColumn = "PermissionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Roles",
            Title = "Roles",
            Singular = "Role",
            PrimaryKeys = ["RoleID"],
            DisplaySql = "x.RoleName",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "RolePermissions", Column = "RoleID" }, new SchemaReference { Table = "UserRoles", Column = "RoleID" }],
            Columns =
            [
                new SchemaColumn { Name = "RoleID", Label = "Role ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "RoleName", Label = "Role Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 50, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Rooms",
            Title = "Rooms",
            Singular = "Room",
            PrimaryKeys = ["RoomID"],
            DisplaySql = "x.RoomNo",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "ClassSchedules", Column = "RoomID" }, new SchemaReference { Table = "ExamSchedules", Column = "RoomID" }],
            Columns =
            [
                new SchemaColumn { Name = "RoomID", Label = "Room ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CampusID", Label = "Campus ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Campuses", FkColumn = "CampusID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "RoomNo", Label = "Room No", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "RoomType", Label = "Room Type", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Capacity", Label = "Capacity", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Sections",
            Title = "Sections",
            Singular = "Section",
            PrimaryKeys = ["SectionID"],
            DisplaySql = "x.Name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "CourseOfferings", Column = "SectionID" }, new SchemaReference { Table = "Enrollments", Column = "SectionID" }],
            Columns =
            [
                new SchemaColumn { Name = "SectionID", Label = "Section ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "SessionID", Label = "Session ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "AcademicSessions", FkColumn = "SessionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "LevelID", Label = "Level ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "ProgramLevels", FkColumn = "LevelID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Capacity", Label = "Capacity", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Staff",
            Title = "Staff",
            Singular = "Staff Member",
            PrimaryKeys = ["StaffID"],
            DisplaySql = "x.EmployeeNo + N' · ' + ISNULL(x.Designation,N'')",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "CourseOfferings", Column = "TeacherID" }, new SchemaReference { Table = "Payroll", Column = "StaffID" }, new SchemaReference { Table = "StaffAttendance", Column = "StaffID" }, new SchemaReference { Table = "Vehicles", Column = "DriverID" }],
            Columns =
            [
                new SchemaColumn { Name = "StaffID", Label = "Staff ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PersonID", Label = "Person ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Persons", FkColumn = "PersonID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CampusID", Label = "Campus ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Campuses", FkColumn = "CampusID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "DepartmentID", Label = "Department ID", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Departments", FkColumn = "DepartmentID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "EmployeeNo", Label = "Employee No", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Designation", Label = "Designation", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "IsTeacher", Label = "Is Teacher", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "JoiningDate", Label = "Joining Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "LeavingDate", Label = "Leaving Date", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "BasicSalary", Label = "Basic Salary", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
            ]
        },
        new SchemaTable
        {
            Name = "StaffAttendance",
            Title = "Staff Attendance",
            Singular = "Staff Attendance",
            PrimaryKeys = ["AttendanceID"],
            DisplaySql = "CAST(x.[AttendanceID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "AttendanceID", Label = "Attendance ID", SqlType = "bigint", ClrKind = "long", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "StaffID", Label = "Staff ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Staff", FkColumn = "StaffID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "AttendanceDate", Label = "Attendance Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CheckIn", Label = "Check In", SqlType = "time", ClrKind = "time", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CheckOut", Label = "Check Out", SqlType = "time", ClrKind = "time", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Status", Label = "Status", SqlType = "char", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 1, FkTable = null, FkColumn = null, Options = ["E", "L", "A", "P"], OptionLabels = ["Excused", "Late", "Absent", "Present"], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "StudentAttendance",
            Title = "Student Attendance",
            Singular = "Student Attendance",
            PrimaryKeys = ["AttendanceID"],
            DisplaySql = "CAST(x.[AttendanceID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "AttendanceID", Label = "Attendance ID", SqlType = "bigint", ClrKind = "long", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "StudentCourseID", Label = "Student Course ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "StudentCourses", FkColumn = "StudentCourseID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "AttendanceDate", Label = "Attendance Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PeriodNo", Label = "Period No", SqlType = "tinyint", ClrKind = "byte", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Status", Label = "Status", SqlType = "char", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 1, FkTable = null, FkColumn = null, Options = ["E", "L", "A", "P"], OptionLabels = ["Excused", "Late", "Absent", "Present"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "MarkedBy", Label = "Marked By", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Users", FkColumn = "UserID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "StudentCourses",
            Title = "Student Courses",
            Singular = "Student Course",
            PrimaryKeys = ["StudentCourseID"],
            DisplaySql = "CAST(x.StudentCourseID AS nvarchar(20))",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "AssignmentSubmissions", Column = "StudentCourseID" }, new SchemaReference { Table = "ExamResults", Column = "StudentCourseID" }, new SchemaReference { Table = "StudentAttendance", Column = "StudentCourseID" }],
            Columns =
            [
                new SchemaColumn { Name = "StudentCourseID", Label = "Student Course ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "EnrollmentID", Label = "Enrollment ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Enrollments", FkColumn = "EnrollmentID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "OfferingID", Label = "Offering ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "CourseOfferings", FkColumn = "OfferingID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "FinalMarks", Label = "Final Marks", SqlType = "decimal", ClrKind = "decimal", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "FinalGrade", Label = "Final Grade", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 5, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "StudentGuardians",
            Title = "Student Guardians",
            Singular = "Student Guardian",
            PrimaryKeys = ["StudentID", "GuardianID"],
            DisplaySql = "CAST(x.[StudentID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "StudentID", Label = "Student ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = "Students", FkColumn = "StudentID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "GuardianID", Label = "Guardian ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = "Guardians", FkColumn = "GuardianID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Relationship", Label = "Relationship", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "IsPrimary", Label = "Is Primary", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Students",
            Title = "Students",
            Singular = "Student",
            PrimaryKeys = ["StudentID"],
            DisplaySql = "x.RegistrationNo",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "Enrollments", Column = "StudentID" }, new SchemaReference { Table = "HostelAllocations", Column = "StudentID" }, new SchemaReference { Table = "StudentGuardians", Column = "StudentID" }, new SchemaReference { Table = "StudentTransport", Column = "StudentID" }],
            Columns =
            [
                new SchemaColumn { Name = "StudentID", Label = "Student ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PersonID", Label = "Person ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Persons", FkColumn = "PersonID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "InstitutionID", Label = "Institution ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Institutions", FkColumn = "InstitutionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "RegistrationNo", Label = "Registration No", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Status", Label = "Status", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["Suspended", "Left", "Graduated", "Active"], OptionLabels = ["Suspended", "Left", "Graduated", "Active"], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "StudentTransport",
            Title = "Student Transport",
            Singular = "Student Transport",
            PrimaryKeys = ["StudentTransportID"],
            DisplaySql = "CAST(x.[StudentTransportID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "StudentTransportID", Label = "Student Transport ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "StudentID", Label = "Student ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Students", FkColumn = "StudentID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "RouteID", Label = "Route ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "TransportRoutes", FkColumn = "RouteID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PickupPoint", Label = "Pickup Point", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 200, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "StartDate", Label = "Start Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "EndDate", Label = "End Date", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Terms",
            Title = "Terms",
            Singular = "Term",
            PrimaryKeys = ["TermID"],
            DisplaySql = "x.Name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "CourseOfferings", Column = "TermID" }, new SchemaReference { Table = "Exams", Column = "TermID" }],
            Columns =
            [
                new SchemaColumn { Name = "TermID", Label = "Term ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "SessionID", Label = "Session ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "AcademicSessions", FkColumn = "SessionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 50, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "StartDate", Label = "Start Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "EndDate", Label = "End Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "TransportRoutes",
            Title = "Transport Routes",
            Singular = "Transport Route",
            PrimaryKeys = ["RouteID"],
            DisplaySql = "x.RouteName",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "StudentTransport", Column = "RouteID" }],
            Columns =
            [
                new SchemaColumn { Name = "RouteID", Label = "Route ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "VehicleID", Label = "Vehicle ID", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Vehicles", FkColumn = "VehicleID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "RouteName", Label = "Route Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 150, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "MonthlyFee", Label = "Monthly Fee", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "UserRoles",
            Title = "User Roles",
            Singular = "User Role",
            PrimaryKeys = ["UserID", "RoleID", "InstitutionID"],
            DisplaySql = "CAST(x.[UserID] AS nvarchar(30))",
            ReadOnly = false,
            Columns =
            [
                new SchemaColumn { Name = "UserID", Label = "User ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = "Users", FkColumn = "UserID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "RoleID", Label = "Role ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = "Roles", FkColumn = "RoleID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "InstitutionID", Label = "Institution ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = "Institutions", FkColumn = "InstitutionID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Users",
            Title = "Users",
            Singular = "User",
            PrimaryKeys = ["UserID"],
            DisplaySql = "x.UserName",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "AuditLogs", Column = "UserID" }, new SchemaReference { Table = "LeaveRequests", Column = "ApprovedBy" }, new SchemaReference { Table = "Notices", Column = "CreatedBy" }, new SchemaReference { Table = "Payments", Column = "ReceivedBy" }, new SchemaReference { Table = "StudentAttendance", Column = "MarkedBy" }, new SchemaReference { Table = "UserRoles", Column = "UserID" }],
            Columns =
            [
                new SchemaColumn { Name = "UserID", Label = "User ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PersonID", Label = "Person ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Persons", FkColumn = "PersonID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "UserName", Label = "User Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "PasswordHash", Label = "Password", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 256, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = true, ShowOnList = false },
                new SchemaColumn { Name = "IsActive", Label = "Is Active", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "LastLoginAt", Label = "Last Login At", SqlType = "datetime2", ClrKind = "datetime", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
            ]
        },
        new SchemaTable
        {
            Name = "Vehicles",
            Title = "Vehicles",
            Singular = "Vehicle",
            PrimaryKeys = ["VehicleID"],
            DisplaySql = "x.RegistrationNo",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "TransportRoutes", Column = "VehicleID" }],
            Columns =
            [
                new SchemaColumn { Name = "VehicleID", Label = "Vehicle ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "CampusID", Label = "Campus ID", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Campuses", FkColumn = "CampusID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "RegistrationNo", Label = "Registration No", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "Capacity", Label = "Capacity", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "DriverID", Label = "Driver ID", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "Staff", FkColumn = "StaffID", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
            ]
        }
    ];

    private static readonly Dictionary<string, SchemaTable> Map =
        Tables.ToDictionary(t => t.Name, StringComparer.OrdinalIgnoreCase);

    public static SchemaTable? Get(string? name) =>
        !string.IsNullOrWhiteSpace(name) && Map.TryGetValue(name, out var table) ? table : null;

    public static bool Exists(string? name) => Get(name) is not null;
}
