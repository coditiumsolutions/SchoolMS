using Microsoft.Data.SqlClient;
using SchoolMS.MCP.Models;
using SchoolMS.MCP.Security;

namespace SchoolMS.MCP.Services;

public sealed class CatalogService
{
    private readonly DatabaseService _database;
    private readonly TenantQueryGuard _tenant;

    public CatalogService(DatabaseService database, TenantQueryGuard tenant)
    {
        _database = database;
        _tenant = tenant;
    }

    public async Task<PagedResult<SchoolItem>> GetSchoolsAsync(
        int? instituteId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var resolvedInstituteId = _tenant.ResolveInstituteId(QueryPaging.OptionalId(instituteId, nameof(instituteId)));
        var paging = QueryPaging.Normalize(page, pageSize, _database.Settings);

        const string filter = """
            FROM dbo.institutes AS i
            WHERE (@instituteId IS NULL OR i.id = @instituteId)
            """;

        var total = await _database.ExecuteScalarIntAsync(
            "SELECT COUNT(1) " + filter,
            parameters => parameters.Add(new SqlParameter("@instituteId", (object?)resolvedInstituteId ?? DBNull.Value)),
            cancellationToken).ConfigureAwait(false);

        var items = await _database.QueryAsync(
            """
            SELECT i.id, i.name, i.type, i.is_active
            """ + "\n" + filter + "\n" + """
            
            ORDER BY i.id
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
            """,
            parameters =>
            {
                parameters.Add(new SqlParameter("@instituteId", (object?)resolvedInstituteId ?? DBNull.Value));
                parameters.Add(new SqlParameter("@offset", paging.Offset));
                parameters.Add(new SqlParameter("@pageSize", paging.PageSize));
            },
            reader => new SchoolItem(
                SqlReaders.GetInt32(reader, "id"),
                SqlReaders.GetString(reader, "name"),
                SqlReaders.GetString(reader, "type"),
                SqlReaders.GetBoolean(reader, "is_active")),
            cancellationToken).ConfigureAwait(false);

        return new PagedResult<SchoolItem>(paging.Page, paging.PageSize, total, items);
    }

    public async Task<PagedResult<BranchItem>> GetBranchesAsync(
        int? instituteId,
        int? campusId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var resolvedInstituteId = _tenant.ResolveInstituteId(QueryPaging.OptionalId(instituteId, nameof(instituteId)));
        var resolvedCampusId = _tenant.ResolveCampusId(QueryPaging.OptionalId(campusId, nameof(campusId)));
        var paging = QueryPaging.Normalize(page, pageSize, _database.Settings);

        const string filter = """
            FROM dbo.campuses AS c
            WHERE (@instituteId IS NULL OR c.institute_id = @instituteId)
              AND (@campusId IS NULL OR c.id = @campusId)
            """;

        var total = await _database.ExecuteScalarIntAsync(
            "SELECT COUNT(1) " + filter,
            parameters => BindCampusFilters(parameters, resolvedInstituteId, resolvedCampusId),
            cancellationToken).ConfigureAwait(false);

        var items = await _database.QueryAsync(
            """
            SELECT c.id, c.institute_id, c.name, c.code, c.city, c.is_active
            """ + "\n" + filter + "\n" + """
            
            ORDER BY c.id
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
            """,
            parameters =>
            {
                BindCampusFilters(parameters, resolvedInstituteId, resolvedCampusId);
                parameters.Add(new SqlParameter("@offset", paging.Offset));
                parameters.Add(new SqlParameter("@pageSize", paging.PageSize));
            },
            reader => new BranchItem(
                SqlReaders.GetInt32(reader, "id"),
                SqlReaders.GetInt32(reader, "institute_id"),
                SqlReaders.GetString(reader, "name"),
                SqlReaders.GetString(reader, "code"),
                SqlReaders.GetNullableString(reader, "city"),
                SqlReaders.GetBoolean(reader, "is_active")),
            cancellationToken).ConfigureAwait(false);

        return new PagedResult<BranchItem>(paging.Page, paging.PageSize, total, items);
    }

    public async Task<CampusItem> CreateCampusAsync(
        int? instituteId,
        string name,
        string code,
        string? principalName,
        string? phone,
        string? email,
        string? address,
        string? city,
        bool isActive,
        CancellationToken cancellationToken)
    {
        var resolvedInstituteId = _tenant.ResolveInstituteId(QueryPaging.OptionalId(instituteId, nameof(instituteId)));
        if (resolvedInstituteId is null or <= 0)
        {
            throw new ArgumentException("InstituteId is required to create a campus.");
        }

        var campusName = RequireText(name, nameof(name), 150);
        var campusCode = RequireText(code, nameof(code), 20);
        var campusPrincipal = OptionalText(principalName, nameof(principalName), 100);
        var campusPhone = OptionalText(phone, nameof(phone), 20);
        var campusEmail = OptionalText(email, nameof(email), 120);
        var campusAddress = OptionalText(address, nameof(address), 255);
        var campusCity = OptionalText(city, nameof(city), 80);

        var instituteExists = await _database.ExecuteScalarIntAsync(
            """
            SELECT COUNT(1)
            FROM dbo.institutes
            WHERE id = @instituteId
            """,
            parameters => parameters.Add(new SqlParameter("@instituteId", resolvedInstituteId.Value)),
            cancellationToken).ConfigureAwait(false);
        if (instituteExists == 0)
        {
            throw new ArgumentException("InstituteId was not found.");
        }

        var duplicate = await _database.ExecuteScalarIntAsync(
            """
            SELECT COUNT(1)
            FROM dbo.campuses
            WHERE institute_id = @instituteId
              AND code = @code
            """,
            parameters =>
            {
                parameters.Add(new SqlParameter("@instituteId", resolvedInstituteId.Value));
                parameters.Add(new SqlParameter("@code", campusCode));
            },
            cancellationToken).ConfigureAwait(false);
        if (duplicate > 0)
        {
            throw new InvalidOperationException("A campus with this code already exists for the institute.");
        }

        var campusId = await _database.ExecuteWriteScalarIntAsync(
            """
            INSERT INTO dbo.campuses
            (
                institute_id,
                name,
                code,
                principal_name,
                phone,
                email,
                address,
                city,
                is_active
            )
            OUTPUT INSERTED.id
            VALUES
            (
                @instituteId,
                @name,
                @code,
                @principalName,
                @phone,
                @email,
                @address,
                @city,
                @isActive
            );
            """,
            parameters =>
            {
                parameters.Add(new SqlParameter("@instituteId", resolvedInstituteId.Value));
                parameters.Add(new SqlParameter("@name", campusName));
                parameters.Add(new SqlParameter("@code", campusCode));
                parameters.Add(new SqlParameter("@principalName", (object?)campusPrincipal ?? DBNull.Value));
                parameters.Add(new SqlParameter("@phone", (object?)campusPhone ?? DBNull.Value));
                parameters.Add(new SqlParameter("@email", (object?)campusEmail ?? DBNull.Value));
                parameters.Add(new SqlParameter("@address", (object?)campusAddress ?? DBNull.Value));
                parameters.Add(new SqlParameter("@city", (object?)campusCity ?? DBNull.Value));
                parameters.Add(new SqlParameter("@isActive", isActive));
            },
            cancellationToken).ConfigureAwait(false);

        return new CampusItem(
            campusId,
            resolvedInstituteId.Value,
            campusName,
            campusCode,
            campusPrincipal,
            campusPhone,
            campusEmail,
            campusAddress,
            campusCity,
            isActive);
    }

    public async Task<PagedResult<ClassItem>> GetClassesAsync(
        int? campusId,
        string? section,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var resolvedCampusId = _tenant.ResolveCampusId(QueryPaging.OptionalId(campusId, nameof(campusId)));
        var resolvedInstituteId = _tenant.ResolveInstituteId(null);
        var resolvedSection = QueryPaging.OptionalSection(section);
        var paging = QueryPaging.Normalize(page, pageSize, _database.Settings);

        const string filter = """
            FROM dbo.classes AS c
            INNER JOIN dbo.academic_years AS ay
                ON ay.id = c.academic_year_id
            WHERE (@campusId IS NULL OR c.campus_id = @campusId)
              AND (
                    @instituteId IS NULL
                    OR EXISTS (
                        SELECT 1
                        FROM dbo.campuses AS camp
                        WHERE camp.id = c.campus_id
                          AND camp.institute_id = @instituteId
                    )
                  )
              AND (@section IS NULL OR c.section = @section)
            """;

        var total = await _database.ExecuteScalarIntAsync(
            "SELECT COUNT(1) " + filter,
            parameters => BindClassFilters(parameters, resolvedCampusId, resolvedInstituteId, resolvedSection),
            cancellationToken).ConfigureAwait(false);

        var items = await _database.QueryAsync(
            """
            SELECT
                c.id,
                c.campus_id,
                c.name,
                c.section,
                c.academic_year_id,
                ay.name AS academic_year_name,
                c.class_teacher_id
            """ + "\n" + filter + "\n" + """
            
            ORDER BY c.campus_id, c.name, c.section, c.id
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
            """,
            parameters =>
            {
                BindClassFilters(parameters, resolvedCampusId, resolvedInstituteId, resolvedSection);
                parameters.Add(new SqlParameter("@offset", paging.Offset));
                parameters.Add(new SqlParameter("@pageSize", paging.PageSize));
            },
            reader => new ClassItem(
                SqlReaders.GetInt32(reader, "id"),
                SqlReaders.GetInt32(reader, "campus_id"),
                SqlReaders.GetString(reader, "name"),
                SqlReaders.GetString(reader, "section"),
                SqlReaders.GetInt32(reader, "academic_year_id"),
                SqlReaders.GetString(reader, "academic_year_name"),
                SqlReaders.GetNullableInt32(reader, "class_teacher_id")),
            cancellationToken).ConfigureAwait(false);

        return new PagedResult<ClassItem>(paging.Page, paging.PageSize, total, items);
    }

    public async Task<PagedResult<SectionItem>> GetSectionsAsync(
        int? campusId,
        int? classId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var resolvedCampusId = _tenant.ResolveCampusId(QueryPaging.OptionalId(campusId, nameof(campusId)));
        var resolvedInstituteId = _tenant.ResolveInstituteId(null);
        var resolvedClassId = QueryPaging.OptionalId(classId, nameof(classId));
        var paging = QueryPaging.Normalize(page, pageSize, _database.Settings);

        const string filter = """
            FROM dbo.classes AS c
            INNER JOIN dbo.academic_years AS ay
                ON ay.id = c.academic_year_id
            WHERE (@campusId IS NULL OR c.campus_id = @campusId)
              AND (
                    @instituteId IS NULL
                    OR EXISTS (
                        SELECT 1
                        FROM dbo.campuses AS camp
                        WHERE camp.id = c.campus_id
                          AND camp.institute_id = @instituteId
                    )
                  )
              AND (@classId IS NULL OR c.id = @classId)
            """;

        var total = await _database.ExecuteScalarIntAsync(
            "SELECT COUNT(1) " + filter,
            parameters => BindSectionFilters(parameters, resolvedCampusId, resolvedInstituteId, resolvedClassId),
            cancellationToken).ConfigureAwait(false);

        var items = await _database.QueryAsync(
            """
            SELECT
                c.id AS class_id,
                c.campus_id,
                c.name AS class_name,
                c.section,
                c.academic_year_id,
                ay.name AS academic_year_name
            """ + "\n" + filter + "\n" + """
            
            ORDER BY c.campus_id, c.name, c.section, c.id
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
            """,
            parameters =>
            {
                BindSectionFilters(parameters, resolvedCampusId, resolvedInstituteId, resolvedClassId);
                parameters.Add(new SqlParameter("@offset", paging.Offset));
                parameters.Add(new SqlParameter("@pageSize", paging.PageSize));
            },
            reader => new SectionItem(
                SqlReaders.GetInt32(reader, "class_id"),
                SqlReaders.GetInt32(reader, "campus_id"),
                SqlReaders.GetString(reader, "class_name"),
                SqlReaders.GetString(reader, "section"),
                SqlReaders.GetInt32(reader, "academic_year_id"),
                SqlReaders.GetString(reader, "academic_year_name")),
            cancellationToken).ConfigureAwait(false);

        return new PagedResult<SectionItem>(paging.Page, paging.PageSize, total, items);
    }

    public async Task<PagedResult<SubjectItem>> GetSubjectsAsync(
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
            FROM dbo.subjects AS sub
            INNER JOIN dbo.classes AS c
                ON c.id = sub.class_id
            LEFT JOIN dbo.staff AS st
                ON st.id = sub.teacher_id
            WHERE (@campusId IS NULL OR c.campus_id = @campusId)
              AND (
                    @instituteId IS NULL
                    OR EXISTS (
                        SELECT 1
                        FROM dbo.campuses AS camp
                        WHERE camp.id = c.campus_id
                          AND camp.institute_id = @instituteId
                    )
                  )
              AND (@classId IS NULL OR c.id = @classId)
              AND (@section IS NULL OR c.section = @section)
            """;

        var total = await _database.ExecuteScalarIntAsync(
            "SELECT COUNT(1) " + filter,
            parameters => BindSubjectFilters(parameters, resolvedCampusId, resolvedInstituteId, resolvedClassId, resolvedSection),
            cancellationToken).ConfigureAwait(false);

        var items = await _database.QueryAsync(
            """
            SELECT
                sub.id,
                sub.class_id,
                c.campus_id,
                c.name AS class_name,
                c.section,
                sub.name,
                sub.code,
                sub.teacher_id,
                st.full_name AS teacher_name
            """ + "\n" + filter + "\n" + """
            
            ORDER BY c.campus_id, c.name, c.section, sub.name, sub.id
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
            """,
            parameters =>
            {
                BindSubjectFilters(parameters, resolvedCampusId, resolvedInstituteId, resolvedClassId, resolvedSection);
                parameters.Add(new SqlParameter("@offset", paging.Offset));
                parameters.Add(new SqlParameter("@pageSize", paging.PageSize));
            },
            reader => new SubjectItem(
                SqlReaders.GetInt32(reader, "id"),
                SqlReaders.GetInt32(reader, "class_id"),
                SqlReaders.GetInt32(reader, "campus_id"),
                SqlReaders.GetString(reader, "class_name"),
                SqlReaders.GetString(reader, "section"),
                SqlReaders.GetString(reader, "name"),
                SqlReaders.GetNullableString(reader, "code"),
                SqlReaders.GetNullableInt32(reader, "teacher_id"),
                SqlReaders.GetNullableString(reader, "teacher_name")),
            cancellationToken).ConfigureAwait(false);

        return new PagedResult<SubjectItem>(paging.Page, paging.PageSize, total, items);
    }

    public async Task<PagedResult<EmployeeItem>> GetEmployeesAsync(
        int? campusId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var resolvedCampusId = _tenant.ResolveCampusId(QueryPaging.OptionalId(campusId, nameof(campusId)));
        var resolvedInstituteId = _tenant.ResolveInstituteId(null);
        var paging = QueryPaging.Normalize(page, pageSize, _database.Settings);

        const string filter = """
            FROM dbo.staff AS st
            WHERE (@campusId IS NULL OR st.campus_id = @campusId)
              AND (
                    @instituteId IS NULL
                    OR EXISTS (
                        SELECT 1
                        FROM dbo.campuses AS camp
                        WHERE camp.id = st.campus_id
                          AND camp.institute_id = @instituteId
                    )
                  )
            """;

        var total = await _database.ExecuteScalarIntAsync(
            "SELECT COUNT(1) " + filter,
            parameters => BindCampusInstituteFilters(parameters, resolvedCampusId, resolvedInstituteId),
            cancellationToken).ConfigureAwait(false);

        var items = await _database.QueryAsync(
            """
            SELECT
                st.id,
                st.campus_id,
                st.employee_no,
                st.full_name,
                st.designation,
                st.gender,
                st.qualification,
                st.joining_date,
                st.leaving_date,
                st.is_active
            """ + "\n" + filter + "\n" + """
            
            ORDER BY st.campus_id, st.employee_no, st.id
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
            """,
            parameters =>
            {
                BindCampusInstituteFilters(parameters, resolvedCampusId, resolvedInstituteId);
                parameters.Add(new SqlParameter("@offset", paging.Offset));
                parameters.Add(new SqlParameter("@pageSize", paging.PageSize));
            },
            reader => new EmployeeItem(
                SqlReaders.GetInt32(reader, "id"),
                SqlReaders.GetInt32(reader, "campus_id"),
                SqlReaders.GetString(reader, "employee_no"),
                SqlReaders.GetString(reader, "full_name"),
                SqlReaders.GetString(reader, "designation"),
                SqlReaders.GetNullableString(reader, "gender"),
                SqlReaders.GetNullableString(reader, "qualification"),
                SqlReaders.GetNullableDateOnly(reader, "joining_date"),
                SqlReaders.GetNullableDateOnly(reader, "leaving_date"),
                SqlReaders.GetBoolean(reader, "is_active")),
            cancellationToken).ConfigureAwait(false);

        return new PagedResult<EmployeeItem>(paging.Page, paging.PageSize, total, items);
    }

    private static string RequireText(string? value, string name, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{name} is required.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new ArgumentOutOfRangeException(name, $"{name} cannot exceed {maxLength} characters.");
        }

        return trimmed;
    }

    private static string? OptionalText(string? value, string name, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new ArgumentOutOfRangeException(name, $"{name} cannot exceed {maxLength} characters.");
        }

        return trimmed;
    }

    private static void BindCampusFilters(SqlParameterCollection parameters, int? instituteId, int? campusId)
    {
        parameters.Add(new SqlParameter("@instituteId", (object?)instituteId ?? DBNull.Value));
        parameters.Add(new SqlParameter("@campusId", (object?)campusId ?? DBNull.Value));
    }

    private static void BindCampusInstituteFilters(SqlParameterCollection parameters, int? campusId, int? instituteId)
    {
        parameters.Add(new SqlParameter("@campusId", (object?)campusId ?? DBNull.Value));
        parameters.Add(new SqlParameter("@instituteId", (object?)instituteId ?? DBNull.Value));
    }

    private static void BindClassFilters(SqlParameterCollection parameters, int? campusId, int? instituteId, string? section)
    {
        BindCampusInstituteFilters(parameters, campusId, instituteId);
        parameters.Add(new SqlParameter("@section", (object?)section ?? DBNull.Value));
    }

    private static void BindSectionFilters(SqlParameterCollection parameters, int? campusId, int? instituteId, int? classId)
    {
        BindCampusInstituteFilters(parameters, campusId, instituteId);
        parameters.Add(new SqlParameter("@classId", (object?)classId ?? DBNull.Value));
    }

    private static void BindSubjectFilters(
        SqlParameterCollection parameters,
        int? campusId,
        int? instituteId,
        int? classId,
        string? section)
    {
        BindCampusInstituteFilters(parameters, campusId, instituteId);
        parameters.Add(new SqlParameter("@classId", (object?)classId ?? DBNull.Value));
        parameters.Add(new SqlParameter("@section", (object?)section ?? DBNull.Value));
    }
}
