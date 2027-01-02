namespace SchoolMS.MCP.Models;

public sealed record SchoolItem(
    int Id,
    string Name,
    string Type,
    bool IsActive);

public sealed record BranchItem(
    int Id,
    int InstituteId,
    string Name,
    string Code,
    string? City,
    bool IsActive);

public sealed record CampusItem(
    int Id,
    int InstituteId,
    string Name,
    string Code,
    string? PrincipalName,
    string? Phone,
    string? Email,
    string? Address,
    string? City,
    bool IsActive);

public sealed record ClassItem(
    int Id,
    int CampusId,
    string Name,
    string Section,
    int AcademicYearId,
    string AcademicYearName,
    int? ClassTeacherId);

public sealed record SectionItem(
    int ClassId,
    int CampusId,
    string ClassName,
    string Section,
    int AcademicYearId,
    string AcademicYearName);

public sealed record SubjectItem(
    int Id,
    int ClassId,
    int CampusId,
    string ClassName,
    string Section,
    string Name,
    string? Code,
    int? TeacherId,
    string? TeacherName);

public sealed record EmployeeItem(
    int Id,
    int CampusId,
    string EmployeeNo,
    string FullName,
    string Designation,
    string? Gender,
    string? Qualification,
    DateOnly? JoiningDate,
    DateOnly? LeavingDate,
    bool IsActive);

public sealed record StudentListItem(
    int Id,
    int CampusId,
    string AdmissionNo,
    string FirstName,
    string? LastName,
    string? Gender,
    string Status,
    int? ClassId,
    string? ClassName,
    string? Section);

public sealed record StudentDetailItem(
    int Id,
    int CampusId,
    string AdmissionNo,
    string FirstName,
    string? LastName,
    string? Gender,
    DateOnly? DateOfBirth,
    string? BloodGroup,
    string? Nationality,
    string? FatherName,
    string? MotherName,
    string? GuardianName,
    string? GuardianRelation,
    DateOnly AdmissionDate,
    DateOnly? LeavingDate,
    string Status,
    int? ClassId,
    string? ClassName,
    string? Section,
    string? RollNo);

public sealed record FeeItem(
    long Id,
    int StudentId,
    int CampusId,
    string AdmissionNo,
    string StudentName,
    int AcademicYearId,
    string AcademicYearName,
    string Title,
    decimal Amount,
    decimal Discount,
    decimal Fine,
    decimal PayableAmount,
    decimal PaidAmount,
    decimal BalanceAmount,
    DateOnly DueDate,
    bool IsUnpaid);
