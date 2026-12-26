using Microsoft.Data.SqlClient;
using SchoolMS.Models;

namespace SchoolMS.Data;

public sealed class SchoolRepository
{
    private readonly DbConnectionFactory _db;

    public SchoolRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<List<School>> GetAllAsync(string? query, string? status)
    {
        var schools = new List<School>();
        await using var connection = _db.Create();
        await connection.OpenAsync();

        await using var command = new SqlCommand("""
            SELECT SchoolId, SchoolName, SchoolCode, Address, Phone, Email, Website, IsActive, CreatedAt
            FROM dbo.Schools
            WHERE (@Query IS NULL
                   OR SchoolName LIKE @Like
                   OR SchoolCode LIKE @Like
                   OR Phone LIKE @Like
                   OR Email LIKE @Like
                   OR Address LIKE @Like)
              AND (@IsActive IS NULL OR IsActive = @IsActive)
            ORDER BY SchoolName, SchoolId;
            """, connection);

        var trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
        command.Parameters.AddWithValue("@Query", (object?)trimmed ?? DBNull.Value);
        command.Parameters.AddWithValue("@Like", trimmed is null ? DBNull.Value : "%" + trimmed + "%");
        command.Parameters.AddWithValue("@IsActive", status switch
        {
            "Active" => true,
            "Inactive" => false,
            _ => DBNull.Value
        });

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            schools.Add(MapSchool(reader));
        }

        return schools;
    }

    public async Task<School?> GetByIdAsync(int schoolId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT SchoolId, SchoolName, SchoolCode, Address, Phone, Email, Website, IsActive, CreatedAt
            FROM dbo.Schools
            WHERE SchoolId = @SchoolId;
            """, connection);
        command.Parameters.AddWithValue("@SchoolId", schoolId);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapSchool(reader) : null;
    }

    public async Task<int> CreateAsync(SchoolFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            INSERT INTO dbo.Schools (SchoolName, SchoolCode, Address, Phone, Email, Website, IsActive)
            OUTPUT INSERTED.SchoolId
            VALUES (@SchoolName, @SchoolCode, @Address, @Phone, @Email, @Website, @IsActive);
            """, connection);
        BindSchool(command, model);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    public async Task UpdateAsync(SchoolFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            UPDATE dbo.Schools
            SET SchoolName = @SchoolName,
                SchoolCode = @SchoolCode,
                Address = @Address,
                Phone = @Phone,
                Email = @Email,
                Website = @Website,
                IsActive = @IsActive
            WHERE SchoolId = @SchoolId;
            """, connection);
        BindSchool(command, model);
        command.Parameters.AddWithValue("@SchoolId", model.SchoolId);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> DeleteAsync(int schoolId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("DELETE FROM dbo.Schools WHERE SchoolId = @SchoolId;", connection);
        command.Parameters.AddWithValue("@SchoolId", schoolId);
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> HasRelatedRecordsAsync(int schoolId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Branches WHERE SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.AcademicSessions WHERE SchoolId = @SchoolId)
                          OR EXISTS (
                                SELECT 1
                                FROM dbo.Students st
                                INNER JOIN dbo.Branches br ON br.BranchId = st.BranchId
                                WHERE br.SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.Guardians WHERE SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.Users WHERE SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.Employees WHERE SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.Departments WHERE SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.Designations WHERE SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.FeeCategories WHERE SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.FeeStructures WHERE SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.Exams WHERE SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.Timetables WHERE SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.Announcements WHERE SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.Transport WHERE SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.LibraryBooks WHERE SchoolId = @SchoolId)
                          OR EXISTS (SELECT 1 FROM dbo.Expenses WHERE SchoolId = @SchoolId)
                     THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@SchoolId", schoolId);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> CodeExistsAsync(string schoolCode, int? excludeSchoolId = null)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.Schools
                WHERE SchoolCode = @SchoolCode
                  AND (@ExcludeId IS NULL OR SchoolId <> @ExcludeId)
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@SchoolCode", schoolCode.Trim());
        command.Parameters.AddWithValue("@ExcludeId", excludeSchoolId is > 0 ? excludeSchoolId : DBNull.Value);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    private static void BindSchool(SqlCommand command, SchoolFormViewModel model)
    {
        command.Parameters.AddWithValue("@SchoolName", model.SchoolName.Trim());
        command.Parameters.AddWithValue("@SchoolCode", model.SchoolCode.Trim());
        command.Parameters.AddWithValue("@Address", NullIfEmpty(model.Address));
        command.Parameters.AddWithValue("@Phone", NullIfEmpty(model.Phone));
        command.Parameters.AddWithValue("@Email", NullIfEmpty(model.Email));
        command.Parameters.AddWithValue("@Website", NullIfEmpty(model.Website));
        command.Parameters.AddWithValue("@IsActive", model.IsActive);
    }

    private static object NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

    private static School MapSchool(SqlDataReader reader) => new()
    {
        SchoolId = reader.GetInt32(0),
        SchoolName = reader.GetString(1),
        SchoolCode = reader.GetString(2),
        Address = reader.IsDBNull(3) ? null : reader.GetString(3),
        Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
        Email = reader.IsDBNull(5) ? null : reader.GetString(5),
        Website = reader.IsDBNull(6) ? null : reader.GetString(6),
        IsActive = reader.GetBoolean(7),
        CreatedAt = reader.GetDateTime(8)
    };
}
