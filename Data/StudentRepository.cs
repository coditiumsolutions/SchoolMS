using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using SchoolMS.Models;

namespace SchoolMS.Data;

public sealed class StudentRepository
{
    private readonly DbConnectionFactory _db;

    public StudentRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task EnsureLookupsAsync()
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();

        await using (var schoolCount = new SqlCommand("SELECT COUNT(*) FROM dbo.Schools;", connection))
        {
            var count = (int)(await schoolCount.ExecuteScalarAsync() ?? 0);
            if (count == 0)
            {
                await using var insertSchool = new SqlCommand("""
                    INSERT INTO dbo.Schools (SchoolName, SchoolCode, Address, Phone, Email, IsActive)
                    VALUES (@Name, @Code, @Address, @Phone, @Email, 1);
                    """, connection);
                insertSchool.Parameters.AddWithValue("@Name", "Crescent International School");
                insertSchool.Parameters.AddWithValue("@Code", "CIS");
                insertSchool.Parameters.AddWithValue("@Address", "Main Campus");
                insertSchool.Parameters.AddWithValue("@Phone", "042-111000111");
                insertSchool.Parameters.AddWithValue("@Email", "info@crescent.edu.pk");
                await insertSchool.ExecuteNonQueryAsync();
            }
        }

        await using (var branchCount = new SqlCommand("SELECT COUNT(*) FROM dbo.Branches;", connection))
        {
            var count = (int)(await branchCount.ExecuteScalarAsync() ?? 0);
            if (count == 0)
            {
                await using var insertBranch = new SqlCommand("""
                    INSERT INTO dbo.Branches (SchoolId, BranchName, BranchCode, Address, IsActive)
                    SELECT TOP (1) SchoolId, @Name, @Code, @Address, 1
                    FROM dbo.Schools
                    ORDER BY SchoolId;
                    """, connection);
                insertBranch.Parameters.AddWithValue("@Name", "Main Campus");
                insertBranch.Parameters.AddWithValue("@Code", "MAIN");
                insertBranch.Parameters.AddWithValue("@Address", "Main Campus");
                await insertBranch.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<List<Student>> GetAllAsync(string? query, int? schoolId, string? status)
    {
        var students = new List<Student>();
        await using var connection = _db.Create();
        await connection.OpenAsync();

        await using var command = new SqlCommand("""
            SELECT s.StudentId, s.SchoolId, s.BranchId, s.StudentCode, s.FullName, s.Gender, s.DateOfBirth,
                   s.BloodGroup, s.AdmissionDate, s.Phone, s.Email, s.Address, s.PhotoPath, s.IsActive, s.CreatedAt,
                   sch.SchoolName, b.BranchName, c.ClassName, sec.SectionName, g.FullName, g.Phone, adm.AdmissionNumber
            FROM dbo.Students s
            INNER JOIN dbo.Schools sch ON sch.SchoolId = s.SchoolId
            INNER JOIN dbo.Branches b ON b.BranchId = s.BranchId
            OUTER APPLY (
                SELECT TOP (1) e.ClassId, e.SectionId
                FROM dbo.StudentEnrollments e
                WHERE e.StudentId = s.StudentId
                ORDER BY e.EnrollmentDate DESC, e.EnrollmentId DESC
            ) enr
            LEFT JOIN dbo.Classes c ON c.ClassId = enr.ClassId
            LEFT JOIN dbo.Sections sec ON sec.SectionId = enr.SectionId
            OUTER APPLY (
                SELECT TOP (1) gd.FullName, gd.Phone
                FROM dbo.StudentGuardians sg
                INNER JOIN dbo.Guardians gd ON gd.GuardianId = sg.GuardianId
                WHERE sg.StudentId = s.StudentId
                ORDER BY sg.IsPrimary DESC, sg.StudentGuardianId
            ) g
            OUTER APPLY (
                SELECT TOP (1) a.AdmissionNumber
                FROM dbo.Admissions a
                WHERE a.StudentId = s.StudentId
                ORDER BY a.AdmissionDate DESC, a.AdmissionId DESC
            ) adm
            WHERE (@Query IS NULL OR s.StudentCode LIKE @Like OR s.FullName LIKE @Like OR s.Phone LIKE @Like OR s.Email LIKE @Like
                   OR g.FullName LIKE @Like OR c.ClassName LIKE @Like OR adm.AdmissionNumber LIKE @Like)
              AND (@SchoolId IS NULL OR s.SchoolId = @SchoolId)
              AND (@Status IS NULL
                   OR (@Status = N'Active' AND s.IsActive = 1)
                   OR (@Status = N'Inactive' AND s.IsActive = 0))
            ORDER BY s.FullName, s.StudentCode;
            """, connection);

        var trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
        command.Parameters.AddWithValue("@Query", (object?)trimmed ?? DBNull.Value);
        command.Parameters.AddWithValue("@Like", trimmed is null ? DBNull.Value : $"%{trimmed}%");
        command.Parameters.AddWithValue("@SchoolId", schoolId is > 0 ? schoolId : DBNull.Value);
        command.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(status) ? DBNull.Value : status.Trim());

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            students.Add(MapStudent(reader));
        }

        return students;
    }

    public async Task<Student?> GetByIdAsync(int studentId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT s.StudentId, s.SchoolId, s.BranchId, s.StudentCode, s.FullName, s.Gender, s.DateOfBirth,
                   s.BloodGroup, s.AdmissionDate, s.Phone, s.Email, s.Address, s.PhotoPath, s.IsActive, s.CreatedAt,
                   sch.SchoolName, b.BranchName, c.ClassName, sec.SectionName, g.FullName, g.Phone, adm.AdmissionNumber
            FROM dbo.Students s
            INNER JOIN dbo.Schools sch ON sch.SchoolId = s.SchoolId
            INNER JOIN dbo.Branches b ON b.BranchId = s.BranchId
            OUTER APPLY (
                SELECT TOP (1) e.ClassId, e.SectionId
                FROM dbo.StudentEnrollments e
                WHERE e.StudentId = s.StudentId
                ORDER BY e.EnrollmentDate DESC, e.EnrollmentId DESC
            ) enr
            LEFT JOIN dbo.Classes c ON c.ClassId = enr.ClassId
            LEFT JOIN dbo.Sections sec ON sec.SectionId = enr.SectionId
            OUTER APPLY (
                SELECT TOP (1) gd.FullName, gd.Phone
                FROM dbo.StudentGuardians sg
                INNER JOIN dbo.Guardians gd ON gd.GuardianId = sg.GuardianId
                WHERE sg.StudentId = s.StudentId
                ORDER BY sg.IsPrimary DESC, sg.StudentGuardianId
            ) g
            OUTER APPLY (
                SELECT TOP (1) a.AdmissionNumber
                FROM dbo.Admissions a
                WHERE a.StudentId = s.StudentId
                ORDER BY a.AdmissionDate DESC, a.AdmissionId DESC
            ) adm
            WHERE s.StudentId = @StudentId;
            """, connection);
        command.Parameters.AddWithValue("@StudentId", studentId);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapStudent(reader) : null;
    }

    public async Task<int> CreateAsync(StudentFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            INSERT INTO dbo.Students
                (SchoolId, BranchId, StudentCode, FullName, Gender, DateOfBirth, BloodGroup, AdmissionDate,
                 Phone, Email, Address, PhotoPath, IsActive)
            OUTPUT INSERTED.StudentId
            VALUES
                (@SchoolId, @BranchId, @StudentCode, @FullName, @Gender, @DateOfBirth, @BloodGroup, @AdmissionDate,
                 @Phone, @Email, @Address, @PhotoPath, @IsActive);
            """, connection);
        BindStudent(command, model);
        var id = await command.ExecuteScalarAsync();
        return Convert.ToInt32(id);
    }

    public async Task UpdateAsync(StudentFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            UPDATE dbo.Students
            SET SchoolId = @SchoolId,
                BranchId = @BranchId,
                StudentCode = @StudentCode,
                FullName = @FullName,
                Gender = @Gender,
                DateOfBirth = @DateOfBirth,
                BloodGroup = @BloodGroup,
                AdmissionDate = @AdmissionDate,
                Phone = @Phone,
                Email = @Email,
                Address = @Address,
                PhotoPath = @PhotoPath,
                IsActive = @IsActive
            WHERE StudentId = @StudentId;
            """, connection);
        BindStudent(command, model);
        command.Parameters.AddWithValue("@StudentId", model.StudentId);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> DeleteAsync(int studentId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("DELETE FROM dbo.Students WHERE StudentId = @StudentId;", connection);
        command.Parameters.AddWithValue("@StudentId", studentId);
        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    public async Task<bool> HasRelatedRecordsAsync(int studentId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.StudentGuardians WHERE StudentId = @StudentId)
                          OR EXISTS (SELECT 1 FROM dbo.Admissions WHERE StudentId = @StudentId)
                          OR EXISTS (SELECT 1 FROM dbo.StudentEnrollments WHERE StudentId = @StudentId)
                          OR EXISTS (SELECT 1 FROM dbo.StudentFees WHERE StudentId = @StudentId)
                          OR EXISTS (SELECT 1 FROM dbo.FeeVouchers WHERE StudentId = @StudentId)
                          OR EXISTS (SELECT 1 FROM dbo.StudentAttendance WHERE StudentId = @StudentId)
                          OR EXISTS (SELECT 1 FROM dbo.ExamResults WHERE StudentId = @StudentId)
                          OR EXISTS (SELECT 1 FROM dbo.BookIssues WHERE StudentId = @StudentId)
                     THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@StudentId", studentId);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> CodeExistsAsync(int schoolId, string studentCode, int? excludeStudentId = null)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.Students
                WHERE SchoolId = @SchoolId
                  AND StudentCode = @StudentCode
                  AND (@ExcludeId IS NULL OR StudentId <> @ExcludeId)
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@SchoolId", schoolId);
        command.Parameters.AddWithValue("@StudentCode", studentCode.Trim());
        command.Parameters.AddWithValue("@ExcludeId", excludeStudentId is > 0 ? excludeStudentId : DBNull.Value);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> BranchBelongsToSchoolAsync(int branchId, int schoolId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM dbo.Branches WHERE BranchId = @BranchId AND SchoolId = @SchoolId
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@BranchId", branchId);
        command.Parameters.AddWithValue("@SchoolId", schoolId);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<List<SelectListItem>> GetSchoolOptionsAsync(int? selectedId = null)
    {
        var items = new List<SelectListItem>();
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT SchoolId, SchoolName
            FROM dbo.Schools
            WHERE IsActive = 1 OR SchoolId = @SelectedId
            ORDER BY SchoolName;
            """, connection);
        command.Parameters.AddWithValue("@SelectedId", selectedId is > 0 ? selectedId : 0);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var id = reader.GetInt32(0);
            items.Add(new SelectListItem(reader.GetString(1), id.ToString(), selectedId == id));
        }

        return items;
    }

    public async Task<List<BranchOption>> GetBranchesAsync()
    {
        var items = new List<BranchOption>();
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT BranchId, SchoolId, BranchName
            FROM dbo.Branches
            WHERE IsActive = 1
            ORDER BY BranchName;
            """, connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(new BranchOption
            {
                BranchId = reader.GetInt32(0),
                SchoolId = reader.GetInt32(1),
                BranchName = reader.GetString(2)
            });
        }

        return items;
    }

    private static void BindStudent(SqlCommand command, StudentFormViewModel model)
    {
        command.Parameters.AddWithValue("@SchoolId", model.SchoolId);
        command.Parameters.AddWithValue("@BranchId", model.BranchId);
        command.Parameters.AddWithValue("@StudentCode", model.StudentCode.Trim());
        command.Parameters.AddWithValue("@FullName", model.FullName.Trim());
        command.Parameters.AddWithValue("@Gender", NullIfEmpty(model.Gender));
        command.Parameters.AddWithValue("@DateOfBirth", model.DateOfBirth.HasValue ? model.DateOfBirth.Value.Date : DBNull.Value);
        command.Parameters.AddWithValue("@BloodGroup", NullIfEmpty(model.BloodGroup));
        command.Parameters.AddWithValue("@AdmissionDate", model.AdmissionDate.HasValue ? model.AdmissionDate.Value.Date : DBNull.Value);
        command.Parameters.AddWithValue("@Phone", NullIfEmpty(model.Phone));
        command.Parameters.AddWithValue("@Email", NullIfEmpty(model.Email));
        command.Parameters.AddWithValue("@Address", NullIfEmpty(model.Address));
        command.Parameters.AddWithValue("@PhotoPath", NullIfEmpty(model.PhotoPath));
        command.Parameters.AddWithValue("@IsActive", model.IsActive);
    }

    private static object NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

    private static Student MapStudent(SqlDataReader reader) => new()
    {
        StudentId = reader.GetInt32(0),
        SchoolId = reader.GetInt32(1),
        BranchId = reader.GetInt32(2),
        StudentCode = reader.GetString(3),
        FullName = reader.GetString(4),
        Gender = reader.IsDBNull(5) ? null : reader.GetString(5),
        DateOfBirth = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
        BloodGroup = reader.IsDBNull(7) ? null : reader.GetString(7),
        AdmissionDate = reader.IsDBNull(8) ? null : reader.GetDateTime(8),
        Phone = reader.IsDBNull(9) ? null : reader.GetString(9),
        Email = reader.IsDBNull(10) ? null : reader.GetString(10),
        Address = reader.IsDBNull(11) ? null : reader.GetString(11),
        PhotoPath = reader.IsDBNull(12) ? null : reader.GetString(12),
        IsActive = reader.GetBoolean(13),
        CreatedAt = reader.GetDateTime(14),
        SchoolName = reader.GetString(15),
        BranchName = reader.GetString(16),
        ClassName = reader.IsDBNull(17) ? null : reader.GetString(17),
        SectionName = reader.IsDBNull(18) ? null : reader.GetString(18),
        GuardianName = reader.IsDBNull(19) ? null : reader.GetString(19),
        GuardianPhone = reader.IsDBNull(20) ? null : reader.GetString(20),
        AdmissionNumber = reader.IsDBNull(21) ? null : reader.GetString(21)
    };
}
