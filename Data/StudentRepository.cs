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

    public async Task<List<Student>> GetAllAsync(string? query, int? schoolId, int? branchId, int? classId, string? status)
    {
        var students = new List<Student>();
        await using var connection = _db.Create();
        await connection.OpenAsync();

        await using var command = new SqlCommand("""
            SELECT s.StudentId, s.BranchId, s.ClassId, s.SectionId, s.StudentCode, s.FullName, s.Gender, s.DateOfBirth,
                   s.BloodGroup, s.AdmissionDate, s.Phone, s.Email, s.Address, s.PhotoPath, s.IsActive, s.CreatedAt,
                   b.SchoolId, sch.SchoolName, b.BranchName, c.ClassName, sec.SectionName, g.FullName, g.Phone, adm.AdmissionNumber
            FROM dbo.Students s
            INNER JOIN dbo.Branches b ON b.BranchId = s.BranchId
            INNER JOIN dbo.Schools sch ON sch.SchoolId = b.SchoolId
            OUTER APPLY (
                SELECT TOP (1) e.ClassId, e.SectionId
                FROM dbo.StudentEnrollments e
                WHERE e.StudentId = s.StudentId
                ORDER BY e.EnrollmentDate DESC, e.EnrollmentId DESC
            ) enr
            LEFT JOIN dbo.Classes c ON c.ClassId = COALESCE(s.ClassId, enr.ClassId)
            LEFT JOIN dbo.Sections sec ON sec.SectionId = COALESCE(s.SectionId, enr.SectionId)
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
                   OR g.FullName LIKE @Like OR c.ClassName LIKE @Like OR adm.AdmissionNumber LIKE @Like
                   OR b.BranchName LIKE @Like OR sch.SchoolName LIKE @Like)
              AND (@SchoolId IS NULL OR b.SchoolId = @SchoolId)
              AND (@BranchId IS NULL OR s.BranchId = @BranchId)
              AND (@ClassId IS NULL OR COALESCE(s.ClassId, enr.ClassId) = @ClassId)
              AND (@Status IS NULL
                   OR (@Status = N'Active' AND s.IsActive = 1)
                   OR (@Status = N'Inactive' AND s.IsActive = 0))
            ORDER BY s.FullName, s.StudentCode;
            """, connection);

        var trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
        command.Parameters.AddWithValue("@Query", (object?)trimmed ?? DBNull.Value);
        command.Parameters.AddWithValue("@Like", trimmed is null ? DBNull.Value : $"%{trimmed}%");
        command.Parameters.AddWithValue("@SchoolId", schoolId is > 0 ? schoolId : DBNull.Value);
        command.Parameters.AddWithValue("@BranchId", branchId is > 0 ? branchId : DBNull.Value);
        command.Parameters.AddWithValue("@ClassId", classId is > 0 ? classId : DBNull.Value);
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
            SELECT s.StudentId, s.BranchId,
                   COALESCE(s.ClassId, enr.ClassId) AS ClassId,
                   COALESCE(s.SectionId, enr.SectionId) AS SectionId,
                   s.StudentCode, s.FullName, s.Gender, s.DateOfBirth,
                   s.BloodGroup, s.AdmissionDate, s.Phone, s.Email, s.Address, s.PhotoPath, s.IsActive, s.CreatedAt,
                   b.SchoolId, sch.SchoolName, b.BranchName, c.ClassName, sec.SectionName, g.FullName, g.Phone, adm.AdmissionNumber
            FROM dbo.Students s
            INNER JOIN dbo.Branches b ON b.BranchId = s.BranchId
            INNER JOIN dbo.Schools sch ON sch.SchoolId = b.SchoolId
            OUTER APPLY (
                SELECT TOP (1) e.ClassId, e.SectionId
                FROM dbo.StudentEnrollments e
                WHERE e.StudentId = s.StudentId
                ORDER BY e.EnrollmentDate DESC, e.EnrollmentId DESC
            ) enr
            LEFT JOIN dbo.Classes c ON c.ClassId = COALESCE(s.ClassId, enr.ClassId)
            LEFT JOIN dbo.Sections sec ON sec.SectionId = COALESCE(s.SectionId, enr.SectionId)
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
                (BranchId, ClassId, SectionId, StudentCode, FullName, Gender, DateOfBirth, BloodGroup, AdmissionDate,
                 Phone, Email, Address, PhotoPath, IsActive)
            OUTPUT INSERTED.StudentId
            VALUES
                (@BranchId, @ClassId, @SectionId, @StudentCode, @FullName, @Gender, @DateOfBirth, @BloodGroup, @AdmissionDate,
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
            SET BranchId = @BranchId,
                ClassId = @ClassId,
                SectionId = @SectionId,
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

    public async Task<bool> CodeExistsAsync(int branchId, string studentCode, int? excludeStudentId = null)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.Students
                WHERE BranchId = @BranchId
                  AND StudentCode = @StudentCode
                  AND (@ExcludeId IS NULL OR StudentId <> @ExcludeId)
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@BranchId", branchId);
        command.Parameters.AddWithValue("@StudentCode", studentCode.Trim());
        command.Parameters.AddWithValue("@ExcludeId", excludeStudentId is > 0 ? excludeStudentId : DBNull.Value);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> BranchExistsAsync(int branchId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Branches WHERE BranchId = @BranchId) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@BranchId", branchId);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> ClassBelongsToBranchAsync(int classId, int branchId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM dbo.Classes WHERE ClassId = @ClassId AND BranchId = @BranchId
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@ClassId", classId);
        command.Parameters.AddWithValue("@BranchId", branchId);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> SectionBelongsToClassAsync(int sectionId, int classId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM dbo.Sections WHERE SectionId = @SectionId AND ClassId = @ClassId
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@SectionId", sectionId);
        command.Parameters.AddWithValue("@ClassId", classId);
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

    public async Task<List<SelectListItem>> GetBranchOptionsAsync(int? selectedId = null, int? schoolId = null)
    {
        var items = new List<SelectListItem>();
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT b.BranchId, b.BranchName, s.SchoolName
            FROM dbo.Branches b
            INNER JOIN dbo.Schools s ON s.SchoolId = b.SchoolId
            WHERE (b.IsActive = 1 OR b.BranchId = @SelectedId)
              AND (@SchoolId IS NULL OR b.SchoolId = @SchoolId OR b.BranchId = @SelectedId)
            ORDER BY s.SchoolName, b.BranchName;
            """, connection);
        command.Parameters.AddWithValue("@SelectedId", selectedId is > 0 ? selectedId : 0);
        command.Parameters.AddWithValue("@SchoolId", schoolId is > 0 ? schoolId : DBNull.Value);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var id = reader.GetInt32(0);
            var text = reader.GetString(1) + " · " + reader.GetString(2);
            items.Add(new SelectListItem(text, id.ToString(), selectedId == id));
        }

        return items;
    }

    public async Task<List<SelectListItem>> GetClassFilterOptionsAsync(int? selectedId = null, int? schoolId = null, int? branchId = null)
    {
        var items = new List<SelectListItem>();
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT c.ClassId, c.ClassName, b.BranchName
            FROM dbo.Classes c
            INNER JOIN dbo.Branches b ON b.BranchId = c.BranchId
            WHERE (c.IsActive = 1 OR c.ClassId = @SelectedId)
              AND (@SchoolId IS NULL OR b.SchoolId = @SchoolId OR c.ClassId = @SelectedId)
              AND (@BranchId IS NULL OR c.BranchId = @BranchId OR c.ClassId = @SelectedId)
            ORDER BY b.BranchName, CASE WHEN c.DisplayOrder IS NULL THEN 1 ELSE 0 END, c.DisplayOrder, c.ClassName;
            """, connection);
        command.Parameters.AddWithValue("@SelectedId", selectedId is > 0 ? selectedId : 0);
        command.Parameters.AddWithValue("@SchoolId", schoolId is > 0 ? schoolId : DBNull.Value);
        command.Parameters.AddWithValue("@BranchId", branchId is > 0 ? branchId : DBNull.Value);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var id = reader.GetInt32(0);
            var text = reader.GetString(1) + " · " + reader.GetString(2);
            items.Add(new SelectListItem(text, id.ToString(), selectedId == id));
        }

        return items;
    }

    public async Task<List<ClassOption>> GetClassesAsync(int? selectedId = null)
    {
        var items = new List<ClassOption>();
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT ClassId, BranchId, ClassName
            FROM dbo.Classes
            WHERE IsActive = 1 OR ClassId = @SelectedId
            ORDER BY ClassName;
            """, connection);
        command.Parameters.AddWithValue("@SelectedId", selectedId is > 0 ? selectedId : 0);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(new ClassOption
            {
                ClassId = reader.GetInt32(0),
                BranchId = reader.GetInt32(1),
                ClassName = reader.GetString(2)
            });
        }

        return items;
    }

    public async Task<List<SectionOption>> GetSectionsAsync(int? selectedId = null)
    {
        var items = new List<SectionOption>();
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT SectionId, ClassId, SectionName
            FROM dbo.Sections
            WHERE IsActive = 1 OR SectionId = @SelectedId
            ORDER BY SectionName;
            """, connection);
        command.Parameters.AddWithValue("@SelectedId", selectedId is > 0 ? selectedId : 0);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(new SectionOption
            {
                SectionId = reader.GetInt32(0),
                ClassId = reader.GetInt32(1),
                SectionName = reader.GetString(2)
            });
        }

        return items;
    }

    private static void BindStudent(SqlCommand command, StudentFormViewModel model)
    {
        command.Parameters.AddWithValue("@BranchId", model.BranchId);
        command.Parameters.AddWithValue("@ClassId", model.ClassId is > 0 ? model.ClassId : DBNull.Value);
        command.Parameters.AddWithValue("@SectionId", model.SectionId is > 0 ? model.SectionId : DBNull.Value);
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
        BranchId = reader.GetInt32(1),
        ClassId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
        SectionId = reader.IsDBNull(3) ? null : reader.GetInt32(3),
        StudentCode = reader.GetString(4),
        FullName = reader.GetString(5),
        Gender = reader.IsDBNull(6) ? null : reader.GetString(6),
        DateOfBirth = reader.IsDBNull(7) ? null : reader.GetDateTime(7),
        BloodGroup = reader.IsDBNull(8) ? null : reader.GetString(8),
        AdmissionDate = reader.IsDBNull(9) ? null : reader.GetDateTime(9),
        Phone = reader.IsDBNull(10) ? null : reader.GetString(10),
        Email = reader.IsDBNull(11) ? null : reader.GetString(11),
        Address = reader.IsDBNull(12) ? null : reader.GetString(12),
        PhotoPath = reader.IsDBNull(13) ? null : reader.GetString(13),
        IsActive = reader.GetBoolean(14),
        CreatedAt = reader.GetDateTime(15),
        SchoolId = reader.GetInt32(16),
        SchoolName = reader.GetString(17),
        BranchName = reader.GetString(18),
        ClassName = reader.IsDBNull(19) ? null : reader.GetString(19),
        SectionName = reader.IsDBNull(20) ? null : reader.GetString(20),
        GuardianName = reader.IsDBNull(21) ? null : reader.GetString(21),
        GuardianPhone = reader.IsDBNull(22) ? null : reader.GetString(22),
        AdmissionNumber = reader.IsDBNull(23) ? null : reader.GetString(23)
    };
}
