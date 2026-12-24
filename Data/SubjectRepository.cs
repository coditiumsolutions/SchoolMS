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

    public async Task<List<Subject>> GetAllAsync(string? query, int? schoolId, string? status)
    {
        var subjects = new List<Subject>();
        await using var connection = _db.Create();
        await connection.OpenAsync();

        await using var command = new SqlCommand("""
            SELECT s.SubjectId, s.SchoolId, s.SubjectName, s.SubjectCode, s.Description, s.IsActive, sch.SchoolName
            FROM dbo.Subjects s
            INNER JOIN dbo.Schools sch ON sch.SchoolId = s.SchoolId
            WHERE (@Query IS NULL
                   OR s.SubjectName LIKE @Like
                   OR s.SubjectCode LIKE @Like
                   OR s.Description LIKE @Like
                   OR sch.SchoolName LIKE @Like)
              AND (@SchoolId IS NULL OR s.SchoolId = @SchoolId)
              AND (@IsActive IS NULL OR s.IsActive = @IsActive)
            ORDER BY sch.SchoolName, s.SubjectName, s.SubjectId;
            """, connection);

        var trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
        command.Parameters.AddWithValue("@Query", (object?)trimmed ?? DBNull.Value);
        command.Parameters.AddWithValue("@Like", trimmed is null ? DBNull.Value : "%" + trimmed + "%");
        command.Parameters.AddWithValue("@SchoolId", schoolId is > 0 ? schoolId : DBNull.Value);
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
            SELECT s.SubjectId, s.SchoolId, s.SubjectName, s.SubjectCode, s.Description, s.IsActive, sch.SchoolName
            FROM dbo.Subjects s
            INNER JOIN dbo.Schools sch ON sch.SchoolId = s.SchoolId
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
            INSERT INTO dbo.Subjects (SchoolId, SubjectName, SubjectCode, Description, IsActive)
            OUTPUT INSERTED.SubjectId
            VALUES (@SchoolId, @SubjectName, @SubjectCode, @Description, @IsActive);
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
            SET SchoolId = @SchoolId,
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

    public async Task<bool> NameExistsAsync(int schoolId, string subjectName, int? excludeSubjectId = null)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.Subjects
                WHERE SchoolId = @SchoolId
                  AND SubjectName = @SubjectName
                  AND (@ExcludeId IS NULL OR SubjectId <> @ExcludeId)
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@SchoolId", schoolId);
        command.Parameters.AddWithValue("@SubjectName", subjectName.Trim());
        command.Parameters.AddWithValue("@ExcludeId", excludeSubjectId is > 0 ? excludeSubjectId : DBNull.Value);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> CodeExistsAsync(int schoolId, string subjectCode, int? excludeSubjectId = null)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.Subjects
                WHERE SchoolId = @SchoolId
                  AND SubjectCode = @SubjectCode
                  AND (@ExcludeId IS NULL OR SubjectId <> @ExcludeId)
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@SchoolId", schoolId);
        command.Parameters.AddWithValue("@SubjectCode", subjectCode.Trim());
        command.Parameters.AddWithValue("@ExcludeId", excludeSubjectId is > 0 ? excludeSubjectId : DBNull.Value);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> SchoolExistsAsync(int schoolId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Schools WHERE SchoolId = @SchoolId) THEN 1 ELSE 0 END;
            """, connection);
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

    private static void BindSubject(SqlCommand command, SubjectFormViewModel model)
    {
        command.Parameters.AddWithValue("@SchoolId", model.SchoolId);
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
        SchoolId = reader.GetInt32(1),
        SubjectName = reader.GetString(2),
        SubjectCode = reader.IsDBNull(3) ? null : reader.GetString(3),
        Description = reader.IsDBNull(4) ? null : reader.GetString(4),
        IsActive = reader.GetBoolean(5),
        SchoolName = reader.GetString(6)
    };
}
