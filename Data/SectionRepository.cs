using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using SchoolMS.Models;

namespace SchoolMS.Data;

public sealed class SectionRepository
{
    private readonly DbConnectionFactory _db;

    public SectionRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<List<ClassSection>> GetAllAsync(string? query, int? schoolId, int? classId, string? status)
    {
        var sections = new List<ClassSection>();
        await using var connection = _db.Create();
        await connection.OpenAsync();

        await using var command = new SqlCommand("""
            SELECT s.SectionId, s.ClassId, s.SectionName, s.Capacity, s.IsActive,
                   c.ClassName, c.ClassCode, c.BranchId, b.BranchName, b.SchoolId, sch.SchoolName
            FROM dbo.Sections s
            INNER JOIN dbo.Classes c ON c.ClassId = s.ClassId
            INNER JOIN dbo.Branches b ON b.BranchId = c.BranchId
            INNER JOIN dbo.Schools sch ON sch.SchoolId = b.SchoolId
            WHERE (@Query IS NULL
                   OR s.SectionName LIKE @Like
                   OR c.ClassName LIKE @Like
                   OR c.ClassCode LIKE @Like
                   OR b.BranchName LIKE @Like
                   OR sch.SchoolName LIKE @Like)
              AND (@SchoolId IS NULL OR b.SchoolId = @SchoolId)
              AND (@ClassId IS NULL OR s.ClassId = @ClassId)
              AND (@IsActive IS NULL OR s.IsActive = @IsActive)
            ORDER BY sch.SchoolName, b.BranchName, CASE WHEN c.DisplayOrder IS NULL THEN 1 ELSE 0 END, c.DisplayOrder, c.ClassName, s.SectionName, s.SectionId;
            """, connection);

        var trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
        command.Parameters.AddWithValue("@Query", (object?)trimmed ?? DBNull.Value);
        command.Parameters.AddWithValue("@Like", trimmed is null ? DBNull.Value : "%" + trimmed + "%");
        command.Parameters.AddWithValue("@SchoolId", schoolId is > 0 ? schoolId : DBNull.Value);
        command.Parameters.AddWithValue("@ClassId", classId is > 0 ? classId : DBNull.Value);
        command.Parameters.AddWithValue("@IsActive", status switch
        {
            "Active" => true,
            "Inactive" => false,
            _ => DBNull.Value
        });

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            sections.Add(MapSection(reader));
        }

        return sections;
    }

    public async Task<ClassSection?> GetByIdAsync(int sectionId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT s.SectionId, s.ClassId, s.SectionName, s.Capacity, s.IsActive,
                   c.ClassName, c.ClassCode, c.BranchId, b.BranchName, b.SchoolId, sch.SchoolName
            FROM dbo.Sections s
            INNER JOIN dbo.Classes c ON c.ClassId = s.ClassId
            INNER JOIN dbo.Branches b ON b.BranchId = c.BranchId
            INNER JOIN dbo.Schools sch ON sch.SchoolId = b.SchoolId
            WHERE s.SectionId = @SectionId;
            """, connection);
        command.Parameters.AddWithValue("@SectionId", sectionId);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapSection(reader) : null;
    }

    public async Task<int> CreateAsync(SectionFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            INSERT INTO dbo.Sections (ClassId, SectionName, Capacity, IsActive)
            OUTPUT INSERTED.SectionId
            VALUES (@ClassId, @SectionName, @Capacity, @IsActive);
            """, connection);
        BindSection(command, model);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    public async Task UpdateAsync(SectionFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            UPDATE dbo.Sections
            SET ClassId = @ClassId,
                SectionName = @SectionName,
                Capacity = @Capacity,
                IsActive = @IsActive
            WHERE SectionId = @SectionId;
            """, connection);
        BindSection(command, model);
        command.Parameters.AddWithValue("@SectionId", model.SectionId);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> DeleteAsync(int sectionId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("DELETE FROM dbo.Sections WHERE SectionId = @SectionId;", connection);
        command.Parameters.AddWithValue("@SectionId", sectionId);
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> HasRelatedRecordsAsync(int sectionId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Students WHERE SectionId = @SectionId)
                          OR EXISTS (SELECT 1 FROM dbo.Admissions WHERE SectionId = @SectionId)
                          OR EXISTS (SELECT 1 FROM dbo.StudentEnrollments WHERE SectionId = @SectionId)
                          OR EXISTS (SELECT 1 FROM dbo.Timetables WHERE SectionId = @SectionId)
                     THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@SectionId", sectionId);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> NameExistsAsync(int classId, string sectionName, int? excludeSectionId = null)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.Sections
                WHERE ClassId = @ClassId
                  AND SectionName = @SectionName
                  AND (@ExcludeId IS NULL OR SectionId <> @ExcludeId)
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@ClassId", classId);
        command.Parameters.AddWithValue("@SectionName", sectionName.Trim());
        command.Parameters.AddWithValue("@ExcludeId", excludeSectionId is > 0 ? excludeSectionId : DBNull.Value);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> ClassExistsAsync(int classId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Classes WHERE ClassId = @ClassId) THEN 1 ELSE 0 END;
            """, connection);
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

    public async Task<List<SelectListItem>> GetClassOptionsAsync(int? selectedId = null, int? schoolId = null)
    {
        var items = new List<SelectListItem>();
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT c.ClassId, c.ClassName, b.BranchName, sch.SchoolName
            FROM dbo.Classes c
            INNER JOIN dbo.Branches b ON b.BranchId = c.BranchId
            INNER JOIN dbo.Schools sch ON sch.SchoolId = b.SchoolId
            WHERE (c.IsActive = 1 OR c.ClassId = @SelectedId)
              AND (@SchoolId IS NULL OR b.SchoolId = @SchoolId OR c.ClassId = @SelectedId)
            ORDER BY sch.SchoolName, b.BranchName, CASE WHEN c.DisplayOrder IS NULL THEN 1 ELSE 0 END, c.DisplayOrder, c.ClassName;
            """, connection);
        command.Parameters.AddWithValue("@SelectedId", selectedId is > 0 ? selectedId : 0);
        command.Parameters.AddWithValue("@SchoolId", schoolId is > 0 ? schoolId : DBNull.Value);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var id = reader.GetInt32(0);
            var text = reader.GetString(1) + " · " + reader.GetString(2) + " · " + reader.GetString(3);
            items.Add(new SelectListItem(text, id.ToString(), selectedId == id));
        }

        return items;
    }

    private static void BindSection(SqlCommand command, SectionFormViewModel model)
    {
        command.Parameters.AddWithValue("@ClassId", model.ClassId);
        command.Parameters.AddWithValue("@SectionName", model.SectionName.Trim());
        command.Parameters.AddWithValue("@Capacity", model.Capacity is null ? DBNull.Value : model.Capacity.Value);
        command.Parameters.AddWithValue("@IsActive", model.IsActive);
    }

    private static ClassSection MapSection(SqlDataReader reader) => new()
    {
        SectionId = reader.GetInt32(0),
        ClassId = reader.GetInt32(1),
        SectionName = reader.GetString(2),
        Capacity = reader.IsDBNull(3) ? null : reader.GetInt32(3),
        IsActive = reader.GetBoolean(4),
        ClassName = reader.GetString(5),
        ClassCode = reader.IsDBNull(6) ? null : reader.GetString(6),
        BranchId = reader.GetInt32(7),
        BranchName = reader.GetString(8),
        SchoolId = reader.GetInt32(9),
        SchoolName = reader.GetString(10)
    };
}
