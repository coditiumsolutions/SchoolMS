using Microsoft.Data.SqlClient;
using SchoolMS.MCP.Models;
using SchoolMS.MCP.Security;

namespace SchoolMS.MCP.Services;

public sealed class StudentService
{
    private readonly DatabaseService _database;
    private readonly TenantQueryGuard _tenant;

    public StudentService(DatabaseService database, TenantQueryGuard tenant)
    {
        _database = database;
        _tenant = tenant;
    }

    public async Task<PagedResult<StudentListItem>> GetStudentsAsync(
        int? campusId,
        int? classId,
        string? section,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var resolvedCampusId = _tenant.ResolveCampusId(QueryPaging.OptionalId(campusId, nameof(campusId)));
        var resolvedInstituteId = _tenant.ResolveInstituteId(null);
        var resolvedClassId = QueryPaging.OptionalId(classId, nameof(classId));
        var resolvedSection = QueryPaging.OptionalSection(section);
        var paging = QueryPaging.Normalize(page, pageSize, _database.Settings);

        const string filter = """
            FROM dbo.students AS s
            LEFT JOIN dbo.enrollments AS e
                ON e.student_id = s.id
               AND e.status = N'studying'
            LEFT JOIN dbo.classes AS c
                ON c.id = e.class_id
            WHERE (@campusId IS NULL OR s.campus_id = @campusId)
              AND (
                    @instituteId IS NULL
                    OR EXISTS (
                        SELECT 1
                        FROM dbo.campuses AS camp
                        WHERE camp.id = s.campus_id
                          AND camp.institute_id = @instituteId
                    )
                  )
              AND (@classId IS NULL OR c.id = @classId)
              AND (@section IS NULL OR c.section = @section)
            """;

        var total = await _database.ExecuteScalarIntAsync(
            "SELECT COUNT(1) " + filter,
            parameters => BindStudentFilters(parameters, resolvedCampusId, resolvedInstituteId, resolvedClassId, resolvedSection),
            cancellationToken).ConfigureAwait(false);

        var items = await _database.QueryAsync(
            """
            SELECT
                s.id,
                s.campus_id,
                s.admission_no,
                s.first_name,
                s.last_name,
                s.gender,
                s.status,
                c.id AS class_id,
                c.name AS class_name,
                c.section
            """ + "\n" + filter + "\n" + """
            
            ORDER BY s.id
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
            """,
            parameters =>
            {
                BindStudentFilters(parameters, resolvedCampusId, resolvedInstituteId, resolvedClassId, resolvedSection);
                parameters.Add(new SqlParameter("@offset", paging.Offset));
                parameters.Add(new SqlParameter("@pageSize", paging.PageSize));
            },
            reader => new StudentListItem(
                SqlReaders.GetInt32(reader, "id"),
                SqlReaders.GetInt32(reader, "campus_id"),
                SqlReaders.GetString(reader, "admission_no"),
                SqlReaders.GetString(reader, "first_name"),
                SqlReaders.GetNullableString(reader, "last_name"),
                SqlReaders.GetNullableString(reader, "gender"),
                SqlReaders.GetString(reader, "status"),
                SqlReaders.GetNullableInt32(reader, "class_id"),
                SqlReaders.GetNullableString(reader, "class_name"),
                SqlReaders.GetNullableString(reader, "section")),
            cancellationToken).ConfigureAwait(false);

        return new PagedResult<StudentListItem>(paging.Page, paging.PageSize, total, items);
    }

    public async Task<StudentDetailItem> GetStudentByIdAsync(int studentId, CancellationToken cancellationToken)
    {
        var id = QueryPaging.RequiredId(studentId, nameof(studentId));
        var student = await _database.QuerySingleAsync(
            """
            SELECT
                s.id,
                s.campus_id,
                s.admission_no,
                s.first_name,
                s.last_name,
                s.gender,
                s.date_of_birth,
                s.blood_group,
                s.nationality,
                s.father_name,
                s.mother_name,
                s.guardian_name,
                s.guardian_relation,
                s.admission_date,
                s.leaving_date,
                s.status,
                c.id AS class_id,
                c.name AS class_name,
                c.section,
                e.roll_no
            FROM dbo.students AS s
            LEFT JOIN dbo.enrollments AS e
                ON e.student_id = s.id
               AND e.status = N'studying'
            LEFT JOIN dbo.classes AS c
                ON c.id = e.class_id
            WHERE s.id = @studentId;
            """,
            parameters => parameters.Add(new SqlParameter("@studentId", id)),
            reader => new StudentDetailItem(
                SqlReaders.GetInt32(reader, "id"),
                SqlReaders.GetInt32(reader, "campus_id"),
                SqlReaders.GetString(reader, "admission_no"),
                SqlReaders.GetString(reader, "first_name"),
                SqlReaders.GetNullableString(reader, "last_name"),
                SqlReaders.GetNullableString(reader, "gender"),
                SqlReaders.GetNullableDateOnly(reader, "date_of_birth"),
                SqlReaders.GetNullableString(reader, "blood_group"),
                SqlReaders.GetNullableString(reader, "nationality"),
                SqlReaders.GetNullableString(reader, "father_name"),
                SqlReaders.GetNullableString(reader, "mother_name"),
                SqlReaders.GetNullableString(reader, "guardian_name"),
                SqlReaders.GetNullableString(reader, "guardian_relation"),
                SqlReaders.GetDateOnly(reader, "admission_date"),
                SqlReaders.GetNullableDateOnly(reader, "leaving_date"),
                SqlReaders.GetString(reader, "status"),
                SqlReaders.GetNullableInt32(reader, "class_id"),
                SqlReaders.GetNullableString(reader, "class_name"),
                SqlReaders.GetNullableString(reader, "section"),
                SqlReaders.GetNullableString(reader, "roll_no")),
            cancellationToken).ConfigureAwait(false);

        if (student is null)
        {
            throw new InvalidOperationException("Student was not found.");
        }

        try
        {
            _tenant.EnsureCampusAccess(student.CampusId);
        }
        catch (UnauthorizedAccessException)
        {
            throw new InvalidOperationException("Student was not found.");
        }

        return student;
    }

    private static void BindStudentFilters(
        SqlParameterCollection parameters,
        int? campusId,
        int? instituteId,
        int? classId,
        string? section)
    {
        parameters.Add(new SqlParameter("@campusId", (object?)campusId ?? DBNull.Value));
        parameters.Add(new SqlParameter("@instituteId", (object?)instituteId ?? DBNull.Value));
        parameters.Add(new SqlParameter("@classId", (object?)classId ?? DBNull.Value));
        parameters.Add(new SqlParameter("@section", (object?)section ?? DBNull.Value));
    }
}
