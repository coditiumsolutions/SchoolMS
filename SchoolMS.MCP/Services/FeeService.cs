using Microsoft.Data.SqlClient;
using SchoolMS.MCP.Models;
using SchoolMS.MCP.Security;

namespace SchoolMS.MCP.Services;

public sealed class FeeService
{
    private const string FeeBalanceCte = """
        WITH fee_balance AS (
            SELECT
                f.id AS fee_id,
                f.student_id,
                f.academic_year_id,
                f.title,
                f.amount,
                f.discount,
                f.fine,
                f.due_date,
                CAST(f.amount - f.discount + f.fine AS decimal(10,2)) AS payable_amount,
                CAST(COALESCE(SUM(CASE WHEN p.status = N'received' THEN p.amount ELSE 0 END), 0) AS decimal(10,2)) AS paid_amount
            FROM dbo.fees AS f
            LEFT JOIN dbo.payments AS p
                ON p.fee_id = f.id
            GROUP BY
                f.id,
                f.student_id,
                f.academic_year_id,
                f.title,
                f.amount,
                f.discount,
                f.fine,
                f.due_date
        )
        """;

    private readonly DatabaseService _database;
    private readonly TenantQueryGuard _tenant;
    private readonly StudentService _students;

    public FeeService(DatabaseService database, TenantQueryGuard tenant, StudentService students)
    {
        _database = database;
        _tenant = tenant;
        _students = students;
    }

    public async Task<PagedResult<FeeItem>> GetStudentFeesAsync(
        int studentId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        await _students.GetStudentByIdAsync(studentId, cancellationToken).ConfigureAwait(false);
        return await QueryFeesAsync(
            studentId: studentId,
            campusId: null,
            classId: null,
            section: null,
            unpaidOnly: false,
            page,
            pageSize,
            cancellationToken).ConfigureAwait(false);
    }

    public Task<PagedResult<FeeItem>> GetUnpaidFeesAsync(
        int? campusId,
        int? classId,
        string? section,
        int? studentId,
        int page,
        int pageSize,
        CancellationToken cancellationToken) =>
        QueryFeesAsync(
            QueryPaging.OptionalId(studentId, nameof(studentId)),
            campusId,
            classId,
            section,
            unpaidOnly: true,
            page,
            pageSize,
            cancellationToken);

    private async Task<PagedResult<FeeItem>> QueryFeesAsync(
        int? studentId,
        int? campusId,
        int? classId,
        string? section,
        bool unpaidOnly,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var resolvedCampusId = _tenant.ResolveCampusId(QueryPaging.OptionalId(campusId, nameof(campusId)));
        var resolvedInstituteId = _tenant.ResolveInstituteId(null);
        var resolvedClassId = QueryPaging.OptionalId(classId, nameof(classId));
        var resolvedSection = QueryPaging.OptionalSection(section);
        var paging = QueryPaging.Normalize(page, pageSize, _database.Settings);

        if (studentId is int requestedStudentId)
        {
            await _students.GetStudentByIdAsync(requestedStudentId, cancellationToken).ConfigureAwait(false);
        }

        const string filter = """
            FROM fee_balance AS fb
            INNER JOIN dbo.students AS s
                ON s.id = fb.student_id
            INNER JOIN dbo.academic_years AS ay
                ON ay.id = fb.academic_year_id
            LEFT JOIN dbo.enrollments AS e
                ON e.student_id = s.id
               AND e.status = N'studying'
            LEFT JOIN dbo.classes AS c
                ON c.id = e.class_id
            WHERE (@studentId IS NULL OR s.id = @studentId)
              AND (@campusId IS NULL OR s.campus_id = @campusId)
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
              AND (@unpaidOnly = 0 OR fb.paid_amount < fb.payable_amount)
            """;

        var total = await _database.ExecuteScalarIntAsync(
            FeeBalanceCte + "\nSELECT COUNT(1)\n" + filter,
            parameters => BindFeeFilters(parameters, studentId, resolvedCampusId, resolvedInstituteId, resolvedClassId, resolvedSection, unpaidOnly),
            cancellationToken).ConfigureAwait(false);

        var items = await _database.QueryAsync(
            FeeBalanceCte + "\n" + """
            
            SELECT
                fb.fee_id,
                s.id AS student_id,
                s.campus_id,
                s.admission_no,
                LTRIM(RTRIM(CONCAT(s.first_name, N' ', ISNULL(s.last_name, N'')))) AS student_name,
                fb.academic_year_id,
                ay.name AS academic_year_name,
                fb.title,
                fb.amount,
                fb.discount,
                fb.fine,
                fb.payable_amount,
                fb.paid_amount,
                CAST(fb.payable_amount - fb.paid_amount AS decimal(10,2)) AS balance_amount,
                fb.due_date,
                CAST(CASE WHEN fb.paid_amount < fb.payable_amount THEN 1 ELSE 0 END AS bit) AS is_unpaid
            """ + "\n" + filter + "\n" + """
            
            ORDER BY fb.due_date, fb.fee_id
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
            """,
            parameters =>
            {
                BindFeeFilters(parameters, studentId, resolvedCampusId, resolvedInstituteId, resolvedClassId, resolvedSection, unpaidOnly);
                parameters.Add(new SqlParameter("@offset", paging.Offset));
                parameters.Add(new SqlParameter("@pageSize", paging.PageSize));
            },
            reader => new FeeItem(
                SqlReaders.GetInt64(reader, "fee_id"),
                SqlReaders.GetInt32(reader, "student_id"),
                SqlReaders.GetInt32(reader, "campus_id"),
                SqlReaders.GetString(reader, "admission_no"),
                SqlReaders.GetString(reader, "student_name"),
                SqlReaders.GetInt32(reader, "academic_year_id"),
                SqlReaders.GetString(reader, "academic_year_name"),
                SqlReaders.GetString(reader, "title"),
                SqlReaders.GetDecimal(reader, "amount"),
                SqlReaders.GetDecimal(reader, "discount"),
                SqlReaders.GetDecimal(reader, "fine"),
                SqlReaders.GetDecimal(reader, "payable_amount"),
                SqlReaders.GetDecimal(reader, "paid_amount"),
                SqlReaders.GetDecimal(reader, "balance_amount"),
                SqlReaders.GetDateOnly(reader, "due_date"),
                SqlReaders.GetBoolean(reader, "is_unpaid")),
            cancellationToken).ConfigureAwait(false);

        return new PagedResult<FeeItem>(paging.Page, paging.PageSize, total, items);
    }

    private static void BindFeeFilters(
        SqlParameterCollection parameters,
        int? studentId,
        int? campusId,
        int? instituteId,
        int? classId,
        string? section,
        bool unpaidOnly)
    {
        parameters.Add(new SqlParameter("@studentId", (object?)studentId ?? DBNull.Value));
        parameters.Add(new SqlParameter("@campusId", (object?)campusId ?? DBNull.Value));
        parameters.Add(new SqlParameter("@instituteId", (object?)instituteId ?? DBNull.Value));
        parameters.Add(new SqlParameter("@classId", (object?)classId ?? DBNull.Value));
        parameters.Add(new SqlParameter("@section", (object?)section ?? DBNull.Value));
        parameters.Add(new SqlParameter("@unpaidOnly", unpaidOnly));
    }
}
