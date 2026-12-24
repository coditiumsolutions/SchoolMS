using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using SchoolMS.Models;

namespace SchoolMS.Data;

public sealed class AcademicSessionRepository
{
    private readonly DbConnectionFactory _db;

    public AcademicSessionRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<List<AcademicSession>> GetAllAsync(string? query, int? schoolId, string? status)
    {
        var sessions = new List<AcademicSession>();
        await using var connection = _db.Create();
        await connection.OpenAsync();

        await using var command = new SqlCommand("""
            SELECT a.AcademicSessionId, a.SchoolId, a.SessionName, a.StartDate, a.EndDate, a.IsCurrent, a.IsActive, s.SchoolName
            FROM dbo.AcademicSessions a
            INNER JOIN dbo.Schools s ON s.SchoolId = a.SchoolId
            WHERE (@Query IS NULL
                   OR a.SessionName LIKE @Like
                   OR s.SchoolName LIKE @Like)
              AND (@SchoolId IS NULL OR a.SchoolId = @SchoolId)
              AND (@IsActive IS NULL OR a.IsActive = @IsActive)
              AND (@IsCurrent IS NULL OR a.IsCurrent = @IsCurrent)
            ORDER BY s.SchoolName, a.StartDate DESC, a.AcademicSessionId DESC;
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
        command.Parameters.AddWithValue("@IsCurrent", status == "Current" ? true : DBNull.Value);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            sessions.Add(MapSession(reader));
        }

        return sessions;
    }

    public async Task<AcademicSession?> GetByIdAsync(int academicSessionId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT a.AcademicSessionId, a.SchoolId, a.SessionName, a.StartDate, a.EndDate, a.IsCurrent, a.IsActive, s.SchoolName
            FROM dbo.AcademicSessions a
            INNER JOIN dbo.Schools s ON s.SchoolId = a.SchoolId
            WHERE a.AcademicSessionId = @AcademicSessionId;
            """, connection);
        command.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapSession(reader) : null;
    }

    public async Task<int> CreateAsync(AcademicSessionFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();

        try
        {
            if (model.IsCurrent)
            {
                await ClearCurrentAsync(connection, transaction, model.SchoolId, null);
            }

            await using var command = new SqlCommand("""
                INSERT INTO dbo.AcademicSessions (SchoolId, SessionName, StartDate, EndDate, IsCurrent, IsActive)
                OUTPUT INSERTED.AcademicSessionId
                VALUES (@SchoolId, @SessionName, @StartDate, @EndDate, @IsCurrent, @IsActive);
                """, connection, transaction);
            BindSession(command, model);
            var id = Convert.ToInt32(await command.ExecuteScalarAsync());
            await transaction.CommitAsync();
            return id;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateAsync(AcademicSessionFormViewModel model)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();

        try
        {
            if (model.IsCurrent)
            {
                await ClearCurrentAsync(connection, transaction, model.SchoolId, model.AcademicSessionId);
            }

            await using var command = new SqlCommand("""
                UPDATE dbo.AcademicSessions
                SET SchoolId = @SchoolId,
                    SessionName = @SessionName,
                    StartDate = @StartDate,
                    EndDate = @EndDate,
                    IsCurrent = @IsCurrent,
                    IsActive = @IsActive
                WHERE AcademicSessionId = @AcademicSessionId;
                """, connection, transaction);
            BindSession(command, model);
            command.Parameters.AddWithValue("@AcademicSessionId", model.AcademicSessionId);
            await command.ExecuteNonQueryAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int academicSessionId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("DELETE FROM dbo.AcademicSessions WHERE AcademicSessionId = @AcademicSessionId;", connection);
        command.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> HasRelatedRecordsAsync(int academicSessionId)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Admissions WHERE AcademicSessionId = @AcademicSessionId)
                          OR EXISTS (SELECT 1 FROM dbo.StudentEnrollments WHERE AcademicSessionId = @AcademicSessionId)
                          OR EXISTS (SELECT 1 FROM dbo.FeeStructures WHERE AcademicSessionId = @AcademicSessionId)
                          OR EXISTS (SELECT 1 FROM dbo.Exams WHERE AcademicSessionId = @AcademicSessionId)
                          OR EXISTS (SELECT 1 FROM dbo.Timetables WHERE AcademicSessionId = @AcademicSessionId)
                     THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
    }

    public async Task<bool> NameExistsAsync(int schoolId, string sessionName, int? excludeSessionId = null)
    {
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.AcademicSessions
                WHERE SchoolId = @SchoolId
                  AND SessionName = @SessionName
                  AND (@ExcludeId IS NULL OR AcademicSessionId <> @ExcludeId)
            ) THEN 1 ELSE 0 END;
            """, connection);
        command.Parameters.AddWithValue("@SchoolId", schoolId);
        command.Parameters.AddWithValue("@SessionName", sessionName.Trim());
        command.Parameters.AddWithValue("@ExcludeId", excludeSessionId is > 0 ? excludeSessionId : DBNull.Value);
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

    private static async Task ClearCurrentAsync(SqlConnection connection, SqlTransaction transaction, int schoolId, int? exceptSessionId)
    {
        await using var command = new SqlCommand("""
            UPDATE dbo.AcademicSessions
            SET IsCurrent = 0
            WHERE SchoolId = @SchoolId
              AND IsCurrent = 1
              AND (@ExceptId IS NULL OR AcademicSessionId <> @ExceptId);
            """, connection, transaction);
        command.Parameters.AddWithValue("@SchoolId", schoolId);
        command.Parameters.AddWithValue("@ExceptId", exceptSessionId is > 0 ? exceptSessionId : DBNull.Value);
        await command.ExecuteNonQueryAsync();
    }

    private static void BindSession(SqlCommand command, AcademicSessionFormViewModel model)
    {
        command.Parameters.AddWithValue("@SchoolId", model.SchoolId);
        command.Parameters.AddWithValue("@SessionName", model.SessionName.Trim());
        command.Parameters.AddWithValue("@StartDate", model.StartDate!.Value.Date);
        command.Parameters.AddWithValue("@EndDate", model.EndDate!.Value.Date);
        command.Parameters.AddWithValue("@IsCurrent", model.IsCurrent);
        command.Parameters.AddWithValue("@IsActive", model.IsActive);
    }

    private static AcademicSession MapSession(SqlDataReader reader) => new()
    {
        AcademicSessionId = reader.GetInt32(0),
        SchoolId = reader.GetInt32(1),
        SessionName = reader.GetString(2),
        StartDate = reader.GetDateTime(3),
        EndDate = reader.GetDateTime(4),
        IsCurrent = reader.GetBoolean(5),
        IsActive = reader.GetBoolean(6),
        SchoolName = reader.GetString(7)
    };
}
