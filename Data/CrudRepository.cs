using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using SchoolMS.Models;

namespace SchoolMS.Data;

public sealed class CrudRepository
{
    private readonly DbConnectionFactory _db;

    public CrudRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<List<CrudRecord>> GetAllAsync(SchemaTable table, string? query, int? campusId = null, int? classId = null, bool inactiveStudentsOnly = false)
    {
        var records = new List<CrudRecord>();
        await using var connection = _db.Create();
        await connection.OpenAsync();

        var sql = BuildSelectSql(table, includeSearch: true, inactiveStudentsOnly);
        await using var command = new SqlCommand(sql, connection);
        var trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
        command.Parameters.AddWithValue("@Query", (object?)trimmed ?? DBNull.Value);
        command.Parameters.AddWithValue("@Like", trimmed is null ? DBNull.Value : "%" + trimmed + "%");
        if (table.Name.Equals("enrollments", StringComparison.OrdinalIgnoreCase) ||
            table.Name.Equals("students", StringComparison.OrdinalIgnoreCase))
        {
            command.Parameters.AddWithValue("@CampusId", campusId is > 0 ? campusId.Value : DBNull.Value);
            command.Parameters.AddWithValue("@ClassId", classId is > 0 ? classId.Value : DBNull.Value);
        }

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            records.Add(MapRecord(table, reader));
        }

        return records;
    }

    public async Task<CrudRecord?> GetByIdAsync(SchemaTable table, string id)
    {
        var keys = ParseId(table, id);
        if (keys is null) return null;

        await using var connection = _db.Create();
        await connection.OpenAsync();
        var sql = BuildSelectSql(table, includeSearch: false, inactiveStudentsOnly: false) + " WHERE " + KeyPredicate(table, "t") + ";";
        await using var command = new SqlCommand(sql, connection);
        BindKeys(command, table, keys);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapRecord(table, reader) : null;
    }

    public async Task<string> CreateAsync(SchemaTable table, Dictionary<string, string?> fields)
    {
        var insertColumns = WritableColumns(table, isEdit: false).ToList();
        await using var connection = _db.Create();
        await connection.OpenAsync();

        var columnSql = string.Join(", ", insertColumns.Select(c => "[" + ColumnStorageName(c) + "]"));
        var valueSql = string.Join(", ", insertColumns.Select(c => "@" + c.Name));
        var outputSql = table.CompositeKey || table.Columns.All(c => !c.IsIdentity)
            ? ""
            : " OUTPUT INSERTED.[" + table.PrimaryKeys[0] + "]";

        await using var command = new SqlCommand($"""
            INSERT INTO dbo.[{table.Name}] ({columnSql})
            {outputSql}
            VALUES ({valueSql});
            """, connection);
        BindFields(command, table, insertColumns, fields, isEdit: false);

        if (string.IsNullOrEmpty(outputSql))
        {
            await command.ExecuteNonQueryAsync();
            return BuildId(table, insertColumns.Where(c => c.IsPrimaryKey).ToDictionary(c => c.Name, c => fields.GetValueOrDefault(c.Name)));
        }

        var newId = await command.ExecuteScalarAsync();
        return Convert.ToString(newId, CultureInfo.InvariantCulture) ?? "";
    }

    public async Task UpdateAsync(SchemaTable table, string id, Dictionary<string, string?> fields)
    {
        var keys = ParseId(table, id) ?? throw new InvalidOperationException("Invalid record id.");
        var updateColumns = WritableColumns(table, isEdit: true).Where(c => !c.IsPrimaryKey || !c.IsIdentity).ToList();
        if (table.CompositeKey)
        {
            updateColumns = WritableColumns(table, isEdit: true).Where(c => !c.IsPrimaryKey).ToList();
        }

        var passwordColumn = table.Columns.FirstOrDefault(c => c.IsPassword);
        var newPassword = passwordColumn is null ? null : fields.GetValueOrDefault(passwordColumn.Name);
        if (passwordColumn is not null && !string.IsNullOrWhiteSpace(newPassword))
        {
            updateColumns.Add(passwordColumn);
        }

        if (updateColumns.Count == 0)
        {
            return;
        }

        await using var connection = _db.Create();
        await connection.OpenAsync();
        var setSql = string.Join(", ", updateColumns.Select(c => "[" + ColumnStorageName(c) + "] = @" + c.Name));
        await using var command = new SqlCommand($"""
            UPDATE dbo.[{table.Name}]
            SET {setSql}
            WHERE {KeyPredicate(table, null)};
            """, connection);
        BindFields(command, table, updateColumns, fields, isEdit: true);
        BindKeys(command, table, keys);
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(SchemaTable table, string id)
    {
        var keys = ParseId(table, id) ?? throw new InvalidOperationException("Invalid record id.");
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand($"DELETE FROM dbo.[{table.Name}] WHERE {KeyPredicate(table, null)};", connection);
        BindKeys(command, table, keys);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> HasRelatedRecordsAsync(SchemaTable table, string id)
    {
        if (table.ReferencedBy.Length == 0) return false;
        var keys = ParseId(table, id);
        if (keys is null) return false;

        await using var connection = _db.Create();
        await connection.OpenAsync();

        foreach (var reference in table.ReferencedBy)
        {
            var parentColumn = table.PrimaryKeys.Length == 1 ? table.PrimaryKeys[0] : table.Column(reference.Column).FkColumn ?? table.PrimaryKeys[0];
            if (!keys.ContainsKey(parentColumn) && table.PrimaryKeys.Length == 1)
            {
                parentColumn = table.PrimaryKeys[0];
            }

            var parentValue = keys.GetValueOrDefault(table.PrimaryKeys[0]);
            if (table.PrimaryKeys.Length == 1)
            {
                await using var command = new SqlCommand($"""
                    SELECT CASE WHEN EXISTS (
                        SELECT 1 FROM dbo.[{reference.Table}] WHERE [{reference.Column}] = @Id
                    ) THEN 1 ELSE 0 END;
                    """, connection);
                command.Parameters.AddWithValue("@Id", ConvertKey(table.Column(table.PrimaryKeys[0]), parentValue));
                if (Convert.ToInt32(await command.ExecuteScalarAsync()) == 1)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public async Task<List<SelectListItem>> GetLookupAsync(string tableName, string? selected)
    {
        var table = SchemaCatalog.Get(tableName) ?? throw new InvalidOperationException("Unknown lookup table.");
        var items = new List<SelectListItem>();
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand(LookupSql(table) + " ORDER BY Label;", connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var value = Convert.ToString(reader.GetValue(0), CultureInfo.InvariantCulture) ?? "";
            var text = reader.IsDBNull(1) ? value : reader.GetString(1);
            items.Add(new SelectListItem(text, value, string.Equals(value, selected, StringComparison.OrdinalIgnoreCase)));
        }

        return items;
    }

    public async Task<List<EnrollmentClassOption>> GetEnrollmentClassOptionsAsync()
    {
        var items = new List<EnrollmentClassOption>();
        await using var connection = _db.Create();
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT x.id, x.name + N'-' + x.section + N' · ' + ISNULL(c.name, N''), x.campus_id
            FROM dbo.classes x
            LEFT JOIN dbo.campuses c ON c.id = x.campus_id
            ORDER BY c.name, x.name, x.section;
            """, connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(new EnrollmentClassOption
            {
                Value = Convert.ToString(reader.GetValue(0), CultureInfo.InvariantCulture) ?? "",
                Text = reader.IsDBNull(1) ? "" : reader.GetString(1),
                CampusId = reader.GetInt32(2)
            });
        }

        return items;
    }

    public Dictionary<string, string?>? ParseId(SchemaTable table, string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        var parts = id.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length != table.PrimaryKeys.Length) return null;
        var keys = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < table.PrimaryKeys.Length; i++)
        {
            keys[table.PrimaryKeys[i]] = parts[i];
        }

        return keys;
    }

    public string RecordId(SchemaTable table, CrudRecord record) =>
        string.Join("-", table.PrimaryKeys.Select(pk => record.Raw(pk)));

    private string BuildSelectSql(SchemaTable table, bool includeSearch, bool inactiveStudentsOnly)
    {
        var selectParts = new List<string>();
        var joins = new List<string>();
        var searchParts = new List<string>();
        var fkIndex = 0;

        foreach (var column in table.Columns)
        {
            selectParts.Add("t.[" + column.Name + "]");
            if (column.ClrKind == "string" || column.FkTable is not null || column.IsPrimaryKey)
            {
                searchParts.Add("CONVERT(nvarchar(400), t.[" + column.Name + "]) LIKE @Like");
            }

            if (column.FkTable is not null)
            {
                var alias = "fk" + fkIndex++;
                var fkTable = SchemaCatalog.Get(column.FkTable)!;
                joins.Add($"LEFT JOIN ({LookupSql(fkTable)}) {alias} ON {alias}.Id = t.[{column.Name}]");
                selectParts.Add(alias + ".Label AS [__fk_" + column.Name + "]");
                searchParts.Add(alias + ".Label LIKE @Like");
            }
        }

        var enrollmentJoin = table.Name.Equals("enrollments", StringComparison.OrdinalIgnoreCase)
            ? "LEFT JOIN dbo.classes enrollment_class ON enrollment_class.id = t.class_id"
            : "";

        var sql = $"""
            SELECT {string.Join(", ", selectParts)}
            FROM dbo.[{table.Name}] t
            {string.Join(Environment.NewLine, joins)}
            {enrollmentJoin}
            """;

        if (includeSearch)
        {
            var enrollmentFilter = table.Name.Equals("enrollments", StringComparison.OrdinalIgnoreCase)
                ? """
                  AND (@CampusId IS NULL OR enrollment_class.campus_id = @CampusId)
                  AND (@ClassId IS NULL OR t.class_id = @ClassId)
                  """
                : "";
            var studentFilter = table.Name.Equals("students", StringComparison.OrdinalIgnoreCase)
                ? """
                  AND (@CampusId IS NULL OR t.campus_id = @CampusId)
                  AND (@ClassId IS NULL OR EXISTS (
                      SELECT 1
                      FROM dbo.enrollments student_enrollment
                      WHERE student_enrollment.student_id = t.id
                        AND student_enrollment.class_id = @ClassId
                  ))
                  """
                : "";
            var inactiveFilter = inactiveStudentsOnly && table.Name.Equals("students", StringComparison.OrdinalIgnoreCase)
                ? "AND t.status <> N'active'"
                : "";
            sql += $"""

                WHERE (@Query IS NULL OR {string.Join(" OR ", searchParts)})
                {enrollmentFilter}
                {studentFilter}
                {inactiveFilter}
                ORDER BY {string.Join(", ", table.PrimaryKeys.Select(pk => "t.[" + pk + "]"))};
                """;
        }

        return sql;
    }

    private static string LookupSql(SchemaTable table) => table.Name switch
    {
        "institutes" => """
            SELECT x.id AS Id, x.name AS Label
            FROM dbo.institutes x
            """,
        "campuses" => """
            SELECT x.id AS Id, x.name + N' · ' + ISNULL(i.name, N'') AS Label
            FROM dbo.campuses x
            LEFT JOIN dbo.institutes i ON i.id = x.institute_id
            """,
        "users" => """
            SELECT x.id AS Id, x.username + N' · ' + x.role AS Label
            FROM dbo.users x
            """,
        "staff" => """
            SELECT x.id AS Id, x.employee_no + N' · ' + x.full_name AS Label
            FROM dbo.staff x
            """,
        "students" => """
            SELECT x.id AS Id, x.admission_no + N' · ' + LTRIM(RTRIM(ISNULL(x.first_name,N'') + N' ' + ISNULL(x.last_name,N''))) AS Label
            FROM dbo.students x
            """,
        "academic_years" => """
            SELECT x.id AS Id, x.name + N' · ' + ISNULL(c.name, N'') AS Label
            FROM dbo.academic_years x
            LEFT JOIN dbo.campuses c ON c.id = x.campus_id
            """,
        "classes" => """
            SELECT x.id AS Id, x.name + N'-' + x.section + N' · ' + ISNULL(c.name, N'') AS Label
            FROM dbo.classes x
            LEFT JOIN dbo.campuses c ON c.id = x.campus_id
            """,
        "subjects" => """
            SELECT x.id AS Id, ISNULL(x.code + N' · ', N'') + x.name + N' · ' + ISNULL(cl.name, N'') + N'-' + ISNULL(cl.section, N'') AS Label
            FROM dbo.subjects x
            LEFT JOIN dbo.classes cl ON cl.id = x.class_id
            """,
        "exams" => """
            SELECT x.id AS Id, x.name AS Label
            FROM dbo.exams x
            """,
        "exam_subjects" => """
            SELECT x.id AS Id, ISNULL(e.name, N'') + N' · ' + ISNULL(s.name, N'') AS Label
            FROM dbo.exam_subjects x
            LEFT JOIN dbo.exams e ON e.id = x.exam_id
            LEFT JOIN dbo.subjects s ON s.id = x.subject_id
            """,
        "fees" => """
            SELECT x.id AS Id, x.title + N' · ' + CONVERT(nvarchar(20), x.student_id) AS Label
            FROM dbo.fees x
            """,
        "modules" => """
            SELECT x.id AS Id, x.code + N' · ' + x.name AS Label
            FROM dbo.modules x
            """,
        "enrollments" => """
            SELECT x.id AS Id, ISNULL(st.admission_no, N'') + N' · ' + ISNULL(cl.name, N'') + N'-' + ISNULL(cl.section, N'') AS Label
            FROM dbo.enrollments x
            LEFT JOIN dbo.students st ON st.id = x.student_id
            LEFT JOIN dbo.classes cl ON cl.id = x.class_id
            """,
        _ => $"SELECT x.[{table.PrimaryKeys[0]}] AS Id, {table.DisplaySql} AS Label FROM dbo.[{table.Name}] x"
    };

    private static IEnumerable<SchemaColumn> WritableColumns(SchemaTable table, bool isEdit) =>
        table.Columns.Where(column =>
            !column.IsIdentity &&
            !column.IsComputed &&
            column.Name is not ("CreatedAt" or "LastLoginAt" or "created_at" or "last_login") &&
            !(column.IsPassword && isEdit));

    private static string ColumnStorageName(SchemaColumn column) => column.Name;

    private void BindFields(SqlCommand command, SchemaTable table, List<SchemaColumn> columns, Dictionary<string, string?> fields, bool isEdit)
    {
        foreach (var column in columns)
        {
            if (column.IsPassword)
            {
                var password = fields.GetValueOrDefault(column.Name);
                command.Parameters.AddWithValue("@" + column.Name, HashPassword(password ?? ""));
                continue;
            }

            command.Parameters.AddWithValue("@" + column.Name, ConvertValue(column, fields.GetValueOrDefault(column.Name)));
        }
    }

    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    private static object ConvertValue(SchemaColumn column, string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return column.IsNullable ? DBNull.Value : DefaultValue(column);
        }

        var value = raw.Trim();
        return column.ClrKind switch
        {
            "int" => int.Parse(value, CultureInfo.InvariantCulture),
            "long" => long.Parse(value, CultureInfo.InvariantCulture),
            "short" => short.Parse(value, CultureInfo.InvariantCulture),
            "byte" => byte.Parse(value, CultureInfo.InvariantCulture),
            "bool" => value is "true" or "True" or "1" or "Yes" or "on",
            "decimal" => decimal.Parse(value, CultureInfo.InvariantCulture),
            "date" => DateTime.Parse(value, CultureInfo.InvariantCulture).Date,
            "datetime" => DateTime.Parse(value, CultureInfo.InvariantCulture),
            "time" => TimeSpan.Parse(value, CultureInfo.InvariantCulture),
            _ => value
        };
    }

    private static object DefaultValue(SchemaColumn column) => column.ClrKind switch
    {
        "bool" => false,
        "int" or "long" or "short" or "byte" or "decimal" => 0,
        "date" or "datetime" => DateTime.UtcNow,
        "time" => TimeSpan.Zero,
        _ => ""
    };

    private static object ConvertKey(SchemaColumn column, string? raw) => ConvertValue(column, raw);

    private static string KeyPredicate(SchemaTable table, string? alias)
    {
        var prefix = string.IsNullOrWhiteSpace(alias) ? "" : alias + ".";
        return string.Join(" AND ", table.PrimaryKeys.Select(pk => prefix + "[" + pk + "] = @pk_" + pk));
    }

    private static void BindKeys(SqlCommand command, SchemaTable table, Dictionary<string, string?> keys)
    {
        foreach (var pk in table.PrimaryKeys)
        {
            command.Parameters.AddWithValue("@pk_" + pk, ConvertKey(table.Column(pk), keys[pk]));
        }
    }

    private static string BuildId(SchemaTable table, Dictionary<string, string?> keys) =>
        string.Join("-", table.PrimaryKeys.Select(pk => keys.GetValueOrDefault(pk) ?? ""));

    private static CrudRecord MapRecord(SchemaTable table, SqlDataReader reader)
    {
        var record = new CrudRecord();
        foreach (var column in table.Columns)
        {
            var ordinal = reader.GetOrdinal(column.Name);
            object? value = reader.IsDBNull(ordinal) ? null : reader.GetValue(ordinal);
            if (value is DateTime dt && column.ClrKind == "date")
            {
                value = dt.Date;
            }

            record.Values[column.Name] = value;
            record.Displays[column.Name] = FormatDisplay(column, value);

            if (column.FkTable is not null)
            {
                var fkOrdinal = reader.GetOrdinal("__fk_" + column.Name);
                if (!reader.IsDBNull(fkOrdinal))
                {
                    record.Displays[column.Name] = reader.GetString(fkOrdinal);
                }
            }
            else if (column.Options.Length > 0 && value is not null)
            {
                var raw = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
                var index = Array.FindIndex(column.Options, option => option.Equals(raw, StringComparison.OrdinalIgnoreCase));
                if (index >= 0)
                {
                    record.Displays[column.Name] = column.OptionLabels[index];
                }
            }
            else if (column.IsPassword)
            {
                record.Displays[column.Name] = "********";
                record.Values[column.Name] = null;
            }
        }

        record.Id = string.Join("-", table.PrimaryKeys.Select(pk => Convert.ToString(record.Values[pk], CultureInfo.InvariantCulture)));
        return record;
    }

    private static string FormatDisplay(SchemaColumn column, object? value)
    {
        if (value is null) return "-";
        if (value is bool flag) return flag ? "Yes" : "No";
        if (value is DateTime dateTime)
        {
            return column.ClrKind == "date" ? dateTime.ToString("dd MMM yyyy") : dateTime.ToString("dd MMM yyyy HH:mm");
        }

        if (value is TimeSpan time) return time.ToString(@"hh\:mm");
        if (value is decimal number) return number.ToString("0.##");
        var text = Convert.ToString(value, CultureInfo.InvariantCulture);
        return string.IsNullOrWhiteSpace(text) ? "-" : text;
    }
}
