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
            Name = "academic_years",
            Title = "Academic Years",
            Singular = "Academic Year",
            PrimaryKeys = ["id"],
            DisplaySql = "x.name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "classes", Column = "academic_year_id" }, new SchemaReference { Table = "exams", Column = "academic_year_id" }, new SchemaReference { Table = "fees", Column = "academic_year_id" }],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "campus_id", Label = "Campus Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "campuses", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "start_date", Label = "Start Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "end_date", Label = "End Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "status", Label = "Status", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["closed", "current", "planned"], OptionLabels = ["closed", "current", "planned"], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "attendance",
            Title = "Attendance",
            Singular = "Attendance",
            PrimaryKeys = ["id"],
            DisplaySql = "CONVERT(nvarchar(30), x.id)",
            ReadOnly = false,
            ReferencedBy = [],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "bigint", ClrKind = "long", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "student_id", Label = "Student Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "students", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "class_id", Label = "Class Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "classes", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "attendance_date", Label = "Attendance Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "status", Label = "Status", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["leave", "late", "absent", "present"], OptionLabels = ["leave", "late", "absent", "present"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "marked_by", Label = "Marked By", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "users", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "campus_modules",
            Title = "Campus Modules",
            Singular = "Campus Module",
            PrimaryKeys = ["campus_id", "module_id"],
            DisplaySql = "CONVERT(nvarchar(20), x.campus_id)",
            ReadOnly = false,
            ReferencedBy = [],
            Columns =
            [
                new SchemaColumn { Name = "campus_id", Label = "Campus Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = "campuses", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "module_id", Label = "Module Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = "modules", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "is_enabled", Label = "Is Enabled", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "campuses",
            Title = "Campuses",
            Singular = "Campus",
            PrimaryKeys = ["id"],
            DisplaySql = "x.name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "academic_years", Column = "campus_id" }, new SchemaReference { Table = "campus_modules", Column = "campus_id" }, new SchemaReference { Table = "classes", Column = "campus_id" }, new SchemaReference { Table = "exams", Column = "campus_id" }, new SchemaReference { Table = "staff", Column = "campus_id" }, new SchemaReference { Table = "students", Column = "campus_id" }, new SchemaReference { Table = "users", Column = "campus_id" }],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "institute_id", Label = "Institute Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "institutes", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 150, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "code", Label = "Code", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "principal_name", Label = "Principal Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "phone", Label = "Phone", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "email", Label = "Email", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 120, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "address", Label = "Address", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 255, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "city", Label = "City", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 80, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "is_active", Label = "Is Active", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "classes",
            Title = "Classes",
            Singular = "Class",
            PrimaryKeys = ["id"],
            DisplaySql = "x.name + N'-' + x.section",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "attendance", Column = "class_id" }, new SchemaReference { Table = "enrollments", Column = "class_id" }, new SchemaReference { Table = "subjects", Column = "class_id" }],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "campus_id", Label = "Campus Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "campuses", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 50, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "section", Label = "Section", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 10, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "academic_year_id", Label = "Academic Year Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "academic_years", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "class_teacher_id", Label = "Class Teacher Id", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "staff", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "enrollments",
            Title = "Enrollments",
            Singular = "Enrollment",
            PrimaryKeys = ["id"],
            DisplaySql = "CONVERT(nvarchar(20), x.id)",
            ReadOnly = false,
            ReferencedBy = [],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "student_id", Label = "Student Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "students", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "class_id", Label = "Class Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "classes", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "roll_no", Label = "Roll No", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "start_date", Label = "Start Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "end_date", Label = "End Date", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "status", Label = "Status", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["graduated", "left", "transferred", "repeat", "promoted", "studying"], OptionLabels = ["graduated", "left", "transferred", "repeat", "promoted", "studying"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "remarks", Label = "Remarks", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 255, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false }
            ]
        },
        new SchemaTable
        {
            Name = "exam_subjects",
            Title = "Exam Subjects",
            Singular = "Exam Subject",
            PrimaryKeys = ["id"],
            DisplaySql = "CONVERT(nvarchar(20), x.id)",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "results", Column = "exam_subject_id" }],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "exam_id", Label = "Exam Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "exams", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "subject_id", Label = "Subject Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "subjects", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "exam_date", Label = "Exam Date", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "total_marks", Label = "Total Marks", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "passing_marks", Label = "Passing Marks", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "exams",
            Title = "Exams",
            Singular = "Exam",
            PrimaryKeys = ["id"],
            DisplaySql = "x.name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "exam_subjects", Column = "exam_id" }],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "campus_id", Label = "Campus Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "campuses", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "academic_year_id", Label = "Academic Year Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "academic_years", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 80, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "start_date", Label = "Start Date", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "end_date", Label = "End Date", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "fees",
            Title = "Fees",
            Singular = "Fee",
            PrimaryKeys = ["id"],
            DisplaySql = "x.title",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "payments", Column = "fee_id" }],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "bigint", ClrKind = "long", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "student_id", Label = "Student Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "students", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "academic_year_id", Label = "Academic Year Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "academic_years", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "title", Label = "Title", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "amount", Label = "Amount", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "discount", Label = "Discount", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "fine", Label = "Fine", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "due_date", Label = "Due Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "institutes",
            Title = "Institutes",
            Singular = "Institute",
            PrimaryKeys = ["id"],
            DisplaySql = "x.name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "campuses", Column = "institute_id" }],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 150, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "type", Label = "Type", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["academy", "university", "college", "school"], OptionLabels = ["academy", "university", "college", "school"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "registration_no", Label = "Registration No", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 50, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "phone", Label = "Phone", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "email", Label = "Email", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 120, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "is_active", Label = "Is Active", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "created_at", Label = "Created At", SqlType = "datetime2", ClrKind = "datetime", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false }
            ]
        },
        new SchemaTable
        {
            Name = "modules",
            Title = "Modules",
            Singular = "Module",
            PrimaryKeys = ["id"],
            DisplaySql = "x.name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "campus_modules", Column = "module_id" }, new SchemaReference { Table = "user_modules", Column = "module_id" }],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "code", Label = "Code", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 40, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 80, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "is_core", Label = "Is Core", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "payments",
            Title = "Payments",
            Singular = "Payment",
            PrimaryKeys = ["id"],
            DisplaySql = "CONVERT(nvarchar(20), x.id)",
            ReadOnly = false,
            ReferencedBy = [],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "bigint", ClrKind = "long", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "fee_id", Label = "Fee Id", SqlType = "bigint", ClrKind = "long", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "fees", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "amount", Label = "Amount", SqlType = "decimal", ClrKind = "decimal", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "paid_date", Label = "Paid Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "payment_method", Label = "Payment Method", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["online", "bank", "cash"], OptionLabels = ["online", "bank", "cash"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "received_by", Label = "Received By", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "users", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "status", Label = "Status", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["refunded", "voided", "received"], OptionLabels = ["refunded", "voided", "received"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "reversed_at", Label = "Reversed At", SqlType = "datetime2", ClrKind = "datetime", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "reversed_by", Label = "Reversed By", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "users", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "reversal_reason", Label = "Reversal Reason", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 200, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false }
            ]
        },
        new SchemaTable
        {
            Name = "results",
            Title = "Results",
            Singular = "Result",
            PrimaryKeys = ["id"],
            DisplaySql = "CONVERT(nvarchar(20), x.id)",
            ReadOnly = false,
            ReferencedBy = [],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "bigint", ClrKind = "long", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "exam_subject_id", Label = "Exam Subject Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "exam_subjects", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "student_id", Label = "Student Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "students", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "obtained_marks", Label = "Obtained Marks", SqlType = "decimal", ClrKind = "decimal", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "remarks", Label = "Remarks", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 150, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "is_absent", Label = "Is Absent", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "staff",
            Title = "Staff",
            Singular = "Staff",
            PrimaryKeys = ["id"],
            DisplaySql = "x.full_name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "classes", Column = "class_teacher_id" }, new SchemaReference { Table = "subjects", Column = "teacher_id" }],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "campus_id", Label = "Campus Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "campuses", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "user_id", Label = "User Id", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "users", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "employee_no", Label = "Employee No", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "full_name", Label = "Full Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "designation", Label = "Designation", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 60, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "gender", Label = "Gender", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["other", "female", "male"], OptionLabels = ["other", "female", "male"], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "date_of_birth", Label = "Date Of Birth", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "cnic", Label = "Cnic", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 15, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "phone", Label = "Phone", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "address", Label = "Address", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 255, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "qualification", Label = "Qualification", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "joining_date", Label = "Joining Date", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "leaving_date", Label = "Leaving Date", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "salary", Label = "Salary", SqlType = "decimal", ClrKind = "decimal", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "is_active", Label = "Is Active", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "students",
            Title = "Students",
            Singular = "Student",
            PrimaryKeys = ["id"],
            DisplaySql = "LTRIM(RTRIM(ISNULL(x.first_name,N'') + N' ' + ISNULL(x.last_name,N'')))",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "attendance", Column = "student_id" }, new SchemaReference { Table = "enrollments", Column = "student_id" }, new SchemaReference { Table = "fees", Column = "student_id" }, new SchemaReference { Table = "results", Column = "student_id" }],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "campus_id", Label = "Campus Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "campuses", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "user_id", Label = "User Id", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "users", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "parent_user_id", Label = "Parent User Id", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "users", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "admission_no", Label = "Admission No", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "first_name", Label = "First Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 60, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "last_name", Label = "Last Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 60, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "gender", Label = "Gender", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["other", "female", "male"], OptionLabels = ["other", "female", "male"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "date_of_birth", Label = "Date Of Birth", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "b_form_cnic", Label = "B Form Cnic", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 15, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "blood_group", Label = "Blood Group", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 5, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "religion", Label = "Religion", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 40, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "nationality", Label = "Nationality", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 40, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "photo_path", Label = "Photo Path", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 255, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "phone", Label = "Phone", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "email", Label = "Email", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 120, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "current_address", Label = "Current Address", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 255, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "permanent_address", Label = "Permanent Address", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 255, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "city", Label = "City", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 80, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "father_name", Label = "Father Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "father_cnic", Label = "Father Cnic", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 15, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "father_phone", Label = "Father Phone", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "father_occupation", Label = "Father Occupation", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 80, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "mother_name", Label = "Mother Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "mother_phone", Label = "Mother Phone", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "guardian_name", Label = "Guardian Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 100, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "guardian_relation", Label = "Guardian Relation", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 40, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "guardian_phone", Label = "Guardian Phone", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "emergency_contact", Label = "Emergency Contact", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "medical_notes", Label = "Medical Notes", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "previous_school", Label = "Previous School", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 150, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "admission_date", Label = "Admission Date", SqlType = "date", ClrKind = "date", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "leaving_date", Label = "Leaving Date", SqlType = "date", ClrKind = "date", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "status", Label = "Status", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["suspended", "graduated", "left", "active"], OptionLabels = ["suspended", "graduated", "left", "active"], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "subjects",
            Title = "Subjects",
            Singular = "Subject",
            PrimaryKeys = ["id"],
            DisplaySql = "x.name",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "exam_subjects", Column = "subject_id" }, new SchemaReference { Table = "timetable", Column = "subject_id" }],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "class_id", Label = "Class Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "classes", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "teacher_id", Label = "Teacher Id", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "staff", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "name", Label = "Name", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 80, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "code", Label = "Code", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "timetable",
            Title = "Timetable",
            Singular = "Timetable",
            PrimaryKeys = ["id"],
            DisplaySql = "x.day_of_week",
            ReadOnly = false,
            ReferencedBy = [],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "subject_id", Label = "Subject Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "subjects", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "day_of_week", Label = "Day Of Week", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["Sun", "Sat", "Fri", "Thu", "Wed", "Tue", "Mon"], OptionLabels = ["Sun", "Sat", "Fri", "Thu", "Wed", "Tue", "Mon"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "start_time", Label = "Start Time", SqlType = "time", ClrKind = "time", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "end_time", Label = "End Time", SqlType = "time", ClrKind = "time", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "room", Label = "Room", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 30, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "user_modules",
            Title = "User Modules",
            Singular = "User Module",
            PrimaryKeys = ["user_id", "module_id"],
            DisplaySql = "CONVERT(nvarchar(20), x.user_id)",
            ReadOnly = false,
            ReferencedBy = [],
            Columns =
            [
                new SchemaColumn { Name = "user_id", Label = "User Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = "users", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "module_id", Label = "Module Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = "modules", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true }
            ]
        },
        new SchemaTable
        {
            Name = "users",
            Title = "Users",
            Singular = "User",
            PrimaryKeys = ["id"],
            DisplaySql = "x.username",
            ReadOnly = false,
            ReferencedBy = [new SchemaReference { Table = "attendance", Column = "marked_by" }, new SchemaReference { Table = "payments", Column = "received_by" }, new SchemaReference { Table = "payments", Column = "reversed_by" }, new SchemaReference { Table = "staff", Column = "user_id" }, new SchemaReference { Table = "students", Column = "parent_user_id" }, new SchemaReference { Table = "students", Column = "user_id" }, new SchemaReference { Table = "user_modules", Column = "user_id" }],
            Columns =
            [
                new SchemaColumn { Name = "id", Label = "Id", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = true, IsComputed = false, IsPrimaryKey = true, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = true, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "campus_id", Label = "Campus Id", SqlType = "int", ClrKind = "int", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = "campuses", FkColumn = "id", Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "username", Label = "Username", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 50, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "password_hash", Label = "Password Hash", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 255, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = true, ShowOnList = false },
                new SchemaColumn { Name = "email", Label = "Email", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 120, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "role", Label = "Role", SqlType = "nvarchar", ClrKind = "string", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 20, FkTable = null, FkColumn = null, Options = ["user", "super_admin", "module_admin", "campus_admin"], OptionLabels = ["user", "super_admin", "module_admin", "campus_admin"], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "is_active", Label = "Is Active", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "last_login", Label = "Last Login", SqlType = "datetime2", ClrKind = "datetime", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = true },
                new SchemaColumn { Name = "failed_login_count", Label = "Failed Login Count", SqlType = "int", ClrKind = "int", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "locked_until", Label = "Locked Until", SqlType = "datetime2", ClrKind = "datetime", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "must_change_password", Label = "Must Change Password", SqlType = "bit", ClrKind = "bool", IsNullable = false, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false },
                new SchemaColumn { Name = "reset_token_hash", Label = "Reset Token Hash", SqlType = "nvarchar", ClrKind = "string", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = 255, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = true, ShowOnList = false },
                new SchemaColumn { Name = "reset_expires_at", Label = "Reset Expires At", SqlType = "datetime2", ClrKind = "datetime", IsNullable = true, IsIdentity = false, IsComputed = false, IsPrimaryKey = false, MaxLength = null, FkTable = null, FkColumn = null, Options = [], OptionLabels = [], HideOnForm = false, IsPassword = false, ShowOnList = false }
            ]
        }
    ];

    private static readonly Dictionary<string, SchemaTable> Map =
        Tables.ToDictionary(t => t.Name, StringComparer.OrdinalIgnoreCase);

    public static SchemaTable? Get(string? name) =>
        !string.IsNullOrWhiteSpace(name) && Map.TryGetValue(name, out var table) ? table : null;

    public static bool Exists(string? name) => Get(name) is not null;
}
