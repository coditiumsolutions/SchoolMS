using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using SchoolMS.Models;

namespace SchoolMS.Data;

public sealed class ClassRepository
{
    private readonly DbConnectionFactory _db;

    public ClassRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<List<SchoolClass>> GetAllAsync(string? query, int? schoolId, string? status)
    {
        var classes = new List<SchoolClass>();
        await using var connection = _db.Create();
        await connection.OpenAsync();

        await using var command = new SqlCommand("""
            SELECT c.ClassId, c.SchoolId, c.ClassName, c.ClassCode, c.DisplayOrder, c.IsActive, s.SchoolName
            FROM dbo.Classes c
            INNER JOIN dbo.Schools s ON s.SchoolId = c.SchoolId
            WHERE (@Query IS NULL
                   OR c.ClassName LIKE @Like
                   OR c.ClassCode LIKE @Like
                   OR s.SchoolName LIKE @Like)
              AND (@SchoolId IS NULL OR c.SchoolId = @SchoolId)
              AND (@IsActive IS NULL OR c.IsActive = @IsActive)
            ORDER BY s.SchoolName, CASE WHEN c.DisplayOrder IS NULL THEN 1 ELSE 0 END, c.DisplayOrder, c.ClassName, c.ClassId;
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
            classes.Add(MapClass(reader));
        }

        return classes;
    }

    public async Task<SchoolClass?> GetByIdAsync(int classId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT c.ClassId, c.SchoolId, c.ClassName, c.ClassCode, c.DisplayOrder, c.IsActive, s.SchoolName
            FROM dbo.Classes c
            INNER JOIN dbo.Schools s ON s.SchoolId = c.SchoolId
            WHERE c.ClassId = @ClassId;
            """, connection);
        command.Parameters.AddWithValue("@ClassId", classId);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapClass(reader) : null;
    }

    public async Task<int> CreateAsync(ClassFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            INSERT INTO dbo.Classes (SchoolId, ClassName, ClassCode, DisplayOrder, IsActive)
            OUTPUT INSERTED.ClassId
            VALUES (@SchoolId, @ClassName, @ClassCode, @DisplayOrder, @IsActive);
            """, connection);
        BindClass(command, model);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    public async Task UpdateAsync(ClassFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            UPDATE dbo.Classes
            SET SchoolId = @SchoolId,
                ClassName = @ClassName,
                ClassCode = @ClassCode,
                DisplayOrder = @DisplayOrder,
                IsActive = @IsActive
            WHERE ClassId = @ClassId;
            """, connection);
        BindClass(command, model);
        command.Parameters.AddWithValue("@ClassId", model.ClassId);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> DeleteAsync(int classId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("DELETE FROM dbo.Classes WHERE ClassId = @ClassId;", connection);
        command.Parameters.AddWithValue("@ClassId", classId);
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> HasRelatedRecordsAsync(int classId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Sections WHERE ClassId = @ClassId)
                          OR EXISTS (SELECT 1 FROM dbo.Admissions WHERE ClassId = @ClassId)
                          OR EXISTS (SELECT 1 FROM dbo.StudentEnrollments WHERE ClassId = @ClassId)
                          OR EXISTS (SELECT 1 FROM dbo.FeeStructures WHERE ClassId = @ClassId)
                          OR EXISTS (SELECT 1 FROM dbo.Exams WHERE ClassId = @ClassId)
                          OR EXISTS (SELECT 1 FROM dbo.Timetables WHERE ClassId = @ClassId)
                     THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@ClassId", classId);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> NameExistsAsync(int schoolId, string className, int? excludeClassId = null)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.Classes
                WHERE SchoolId = @SchoolId
                  AND ClassName = @ClassName
                  AND (@ExcludeId IS NULL OR ClassId <> @ExcludeId)
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@SchoolId", schoolId);
        command.Parameters.AddWithValue("@ClassName", className.Trim());
        command.Parameters.AddWithValue("@ExcludeId", excludeClassId is > 0 ? excludeClassId : DBNull.Value);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> CodeExistsAsync(int schoolId, string classCode, int? excludeClassId = null)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.Classes
                WHERE SchoolId = @SchoolId
                  AND ClassCode = @ClassCode
                  AND (@ExcludeId IS NULL OR ClassId <> @ExcludeId)
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@SchoolId", schoolId);
        command.Parameters.AddWithValue("@ClassCode", classCode.Trim());
        command.Parameters.AddWithValue("@ExcludeId", excludeClassId is > 0 ? excludeClassId : DBNull.Value);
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

    private static void BindClass(SqlCommand command, ClassFormViewModel model)
    {
        command.Parameters.AddWithValue("@SchoolId", model.SchoolId);
        command.Parameters.AddWithValue("@ClassName", model.ClassName.Trim());
        command.Parameters.AddWithValue("@ClassCode", NullIfEmpty(model.ClassCode));
        command.Parameters.AddWithValue("@DisplayOrder", model.DisplayOrder is null ? DBNull.Value : model.DisplayOrder.Value);
        command.Parameters.AddWithValue("@IsActive", model.IsActive);
    }

    private static object NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

    private static SchoolClass MapClass(SqlDataReader reader) => new()
    {
        ClassId = reader.GetInt32(0),
        SchoolId = reader.GetInt32(1),
        ClassName = reader.GetString(2),
        ClassCode = reader.IsDBNull(3) ? null : reader.GetString(3),
        DisplayOrder = reader.IsDBNull(4) ? null : reader.GetInt32(4),
        IsActive = reader.GetBoolean(5),
        SchoolName = reader.GetString(6)
    };
}
