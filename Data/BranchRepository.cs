using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using SchoolMS.Models;

namespace SchoolMS.Data;

public sealed class BranchRepository
{
    private readonly DbConnectionFactory _db;

    public BranchRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<List<Branch>> GetAllAsync(string? query, int? schoolId, string? status)
    {
        var branches = new List<Branch>();
        await using var connection = _db.Create();
        await connection.OpenAsync();

        await using var command = new SqlCommand("""
            SELECT b.BranchId, b.SchoolId, b.BranchName, b.BranchCode, b.Address, b.Phone, b.IsActive, b.CreatedAt, s.SchoolName
            FROM dbo.Branches b
            INNER JOIN dbo.Schools s ON s.SchoolId = b.SchoolId
            WHERE (@Query IS NULL
                   OR b.BranchName LIKE @Like
                   OR b.BranchCode LIKE @Like
                   OR b.Phone LIKE @Like
                   OR b.Address LIKE @Like
                   OR s.SchoolName LIKE @Like)
              AND (@SchoolId IS NULL OR b.SchoolId = @SchoolId)
              AND (@IsActive IS NULL OR b.IsActive = @IsActive)
            ORDER BY s.SchoolName, b.BranchName, b.BranchId;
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
            branches.Add(MapBranch(reader));
        }

        return branches;
    }

    public async Task<Branch?> GetByIdAsync(int branchId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT b.BranchId, b.SchoolId, b.BranchName, b.BranchCode, b.Address, b.Phone, b.IsActive, b.CreatedAt, s.SchoolName
            FROM dbo.Branches b
            INNER JOIN dbo.Schools s ON s.SchoolId = b.SchoolId
            WHERE b.BranchId = @BranchId;
            """, connection);
        command.Parameters.AddWithValue("@BranchId", branchId);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapBranch(reader) : null;
    }

    public async Task<int> CreateAsync(BranchFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            INSERT INTO dbo.Branches (SchoolId, BranchName, BranchCode, Address, Phone, IsActive)
            OUTPUT INSERTED.BranchId
            VALUES (@SchoolId, @BranchName, @BranchCode, @Address, @Phone, @IsActive);
            """, connection);
        BindBranch(command, model);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    public async Task UpdateAsync(BranchFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            UPDATE dbo.Branches
            SET SchoolId = @SchoolId,
                BranchName = @BranchName,
                BranchCode = @BranchCode,
                Address = @Address,
                Phone = @Phone,
                IsActive = @IsActive
            WHERE BranchId = @BranchId;
            """, connection);
        BindBranch(command, model);
        command.Parameters.AddWithValue("@BranchId", model.BranchId);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> DeleteAsync(int branchId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("DELETE FROM dbo.Branches WHERE BranchId = @BranchId;", connection);
        command.Parameters.AddWithValue("@BranchId", branchId);
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> HasRelatedRecordsAsync(int branchId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Classes WHERE BranchId = @BranchId)
                          OR EXISTS (SELECT 1 FROM dbo.Subjects WHERE BranchId = @BranchId)
                          OR EXISTS (SELECT 1 FROM dbo.Students WHERE BranchId = @BranchId)
                          OR EXISTS (SELECT 1 FROM dbo.Users WHERE BranchId = @BranchId)
                          OR EXISTS (SELECT 1 FROM dbo.Employees WHERE BranchId = @BranchId)
                          OR EXISTS (SELECT 1 FROM dbo.FeeStructures WHERE BranchId = @BranchId)
                          OR EXISTS (SELECT 1 FROM dbo.Exams WHERE BranchId = @BranchId)
                          OR EXISTS (SELECT 1 FROM dbo.Timetables WHERE BranchId = @BranchId)
                          OR EXISTS (SELECT 1 FROM dbo.Announcements WHERE BranchId = @BranchId)
                          OR EXISTS (SELECT 1 FROM dbo.Transport WHERE BranchId = @BranchId)
                          OR EXISTS (SELECT 1 FROM dbo.Expenses WHERE BranchId = @BranchId)
                     THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@BranchId", branchId);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> CodeExistsAsync(int schoolId, string branchCode, int? excludeBranchId = null)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.Branches
                WHERE SchoolId = @SchoolId
                  AND BranchCode = @BranchCode
                  AND (@ExcludeId IS NULL OR BranchId <> @ExcludeId)
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@SchoolId", schoolId);
        command.Parameters.AddWithValue("@BranchCode", branchCode.Trim());
        command.Parameters.AddWithValue("@ExcludeId", excludeBranchId is > 0 ? excludeBranchId : DBNull.Value);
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

    private static void BindBranch(SqlCommand command, BranchFormViewModel model)
    {
        command.Parameters.AddWithValue("@SchoolId", model.SchoolId);
        command.Parameters.AddWithValue("@BranchName", model.BranchName.Trim());
        command.Parameters.AddWithValue("@BranchCode", model.BranchCode.Trim());
        command.Parameters.AddWithValue("@Address", NullIfEmpty(model.Address));
        command.Parameters.AddWithValue("@Phone", NullIfEmpty(model.Phone));
        command.Parameters.AddWithValue("@IsActive", model.IsActive);
    }

    private static object NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

    private static Branch MapBranch(SqlDataReader reader) => new()
    {
        BranchId = reader.GetInt32(0),
        SchoolId = reader.GetInt32(1),
        BranchName = reader.GetString(2),
        BranchCode = reader.GetString(3),
        Address = reader.IsDBNull(4) ? null : reader.GetString(4),
        Phone = reader.IsDBNull(5) ? null : reader.GetString(5),
        IsActive = reader.GetBoolean(6),
        CreatedAt = reader.GetDateTime(7),
        SchoolName = reader.GetString(8)
    };
}
