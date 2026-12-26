using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using SchoolMS.Models;

namespace SchoolMS.Data;

public sealed class SubjectRepository
{
    private readonly DbConnectionFactory _db;

    public SubjectRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<List<Subject>> GetAllAsync(string? query, int? schoolId, int? branchId, string? status)
    {
        var subjects = new List<Subject>();
        await using var connection = _db.Create();
        await connection.OpenAsync();

        await using var command = new SqlCommand("""
            SELECT s.SubjectId, s.BranchId, s.SubjectName, s.SubjectCode, s.Description, s.IsActive,
                   b.BranchName, b.SchoolId, sch.SchoolName
            FROM dbo.Subjects s
            INNER JOIN dbo.Branches b ON b.BranchId = s.BranchId
            INNER JOIN dbo.Schools sch ON sch.SchoolId = b.SchoolId
            WHERE (@Query IS NULL
                   OR s.SubjectName LIKE @Like
                   OR s.SubjectCode LIKE @Like
                   OR s.Description LIKE @Like
                   OR b.BranchName LIKE @Like
                   OR sch.SchoolName LIKE @Like)
              AND (@SchoolId IS NULL OR b.SchoolId = @SchoolId)
              AND (@BranchId IS NULL OR s.BranchId = @BranchId)
              AND (@IsActive IS NULL OR s.IsActive = @IsActive)
            ORDER BY sch.SchoolName, b.BranchName, s.SubjectName, s.SubjectId;
            """, connection);

        var trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
        command.Parameters.AddWithValue("@Query", (object?)trimmed ?? DBNull.Value);
        command.Parameters.AddWithValue("@Like", trimmed is null ? DBNull.Value : "%" + trimmed + "%");
        command.Parameters.AddWithValue("@SchoolId", schoolId is > 0 ? schoolId : DBNull.Value);
        command.Parameters.AddWithValue("@BranchId", branchId is > 0 ? branchId : DBNull.Value);
        command.Parameters.AddWithValue("@IsActive", status switch
        {
            "Active" => true,
            "Inactive" => false,
            _ => DBNull.Value
        });

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            subjects.Add(MapSubject(reader));
        }

        return subjects;
    }

    public async Task<Subject?> GetByIdAsync(int subjectId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT s.SubjectId, s.BranchId, s.SubjectName, s.SubjectCode, s.Description, s.IsActive,
                   b.BranchName, b.SchoolId, sch.SchoolName
            FROM dbo.Subjects s
            INNER JOIN dbo.Branches b ON b.BranchId = s.BranchId
            INNER JOIN dbo.Schools sch ON sch.SchoolId = b.SchoolId
            WHERE s.SubjectId = @SubjectId;
            """, connection);
        command.Parameters.AddWithValue("@SubjectId", subjectId);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapSubject(reader) : null;
    }

    public async Task<int> CreateAsync(SubjectFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            INSERT INTO dbo.Subjects (BranchId, SubjectName, SubjectCode, Description, IsActive)
            OUTPUT INSERTED.SubjectId
            VALUES (@BranchId, @SubjectName, @SubjectCode, @Description, @IsActive);
            """, connection);
        BindSubject(command, model);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    public async Task UpdateAsync(SubjectFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            UPDATE dbo.Subjects
            SET BranchId = @BranchId,
                SubjectName = @SubjectName,
                SubjectCode = @SubjectCode,
                Description = @Description,
                IsActive = @IsActive
            WHERE SubjectId = @SubjectId;
            """, connection);
        BindSubject(command, model);
        command.Parameters.AddWithValue("@SubjectId", model.SubjectId);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> DeleteAsync(int subjectId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("DELETE FROM dbo.Subjects WHERE SubjectId = @SubjectId;", connection);
        command.Parameters.AddWithValue("@SubjectId", subjectId);
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> HasRelatedRecordsAsync(int subjectId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.ExamSubjects WHERE SubjectId = @SubjectId)
                          OR EXISTS (SELECT 1 FROM dbo.TimetablePeriods WHERE SubjectId = @SubjectId)
                     THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@SubjectId", subjectId);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> NameExistsAsync(int branchId, string subjectName, int? excludeSubjectId = null)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.Subjects
                WHERE BranchId = @BranchId
                  AND SubjectName = @SubjectName
                  AND (@ExcludeId IS NULL OR SubjectId <> @ExcludeId)
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@BranchId", branchId);
        command.Parameters.AddWithValue("@SubjectName", subjectName.Trim());
        command.Parameters.AddWithValue("@ExcludeId", excludeSubjectId is > 0 ? excludeSubjectId : DBNull.Value);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> CodeExistsAsync(int branchId, string subjectCode, int? excludeSubjectId = null)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.Subjects
                WHERE BranchId = @BranchId
                  AND SubjectCode = @SubjectCode
                  AND (@ExcludeId IS NULL OR SubjectId <> @ExcludeId)
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@BranchId", branchId);
        command.Parameters.AddWithValue("@SubjectCode", subjectCode.Trim());
        command.Parameters.AddWithValue("@ExcludeId", excludeSubjectId is > 0 ? excludeSubjectId : DBNull.Value);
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

    private static void BindSubject(SqlCommand command, SubjectFormViewModel model)
    {
        command.Parameters.AddWithValue("@BranchId", model.BranchId);
        command.Parameters.AddWithValue("@SubjectName", model.SubjectName.Trim());
        command.Parameters.AddWithValue("@SubjectCode", NullIfEmpty(model.SubjectCode));
        command.Parameters.AddWithValue("@Description", NullIfEmpty(model.Description));
        command.Parameters.AddWithValue("@IsActive", model.IsActive);
    }

    private static object NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

    private static Subject MapSubject(SqlDataReader reader) => new()
    {
        SubjectId = reader.GetInt32(0),
        BranchId = reader.GetInt32(1),
        SubjectName = reader.GetString(2),
        SubjectCode = reader.IsDBNull(3) ? null : reader.GetString(3),
        Description = reader.IsDBNull(4) ? null : reader.GetString(4),
        IsActive = reader.GetBoolean(5),
        BranchName = reader.GetString(6),
        SchoolId = reader.GetInt32(7),
        SchoolName = reader.GetString(8)
    };
}
