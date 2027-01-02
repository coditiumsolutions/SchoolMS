using Microsoft.Data.SqlClient;

namespace SchoolMS.MCP.Services;

internal static class SqlReaders
{
    public static string GetString(SqlDataReader reader, string name) =>
        reader.GetString(reader.GetOrdinal(name));

    public static string? GetNullableString(SqlDataReader reader, string name)
    {
        var ordinal = reader.GetOrdinal(name);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    public static int GetInt32(SqlDataReader reader, string name) =>
        reader.GetInt32(reader.GetOrdinal(name));

    public static int? GetNullableInt32(SqlDataReader reader, string name)
    {
        var ordinal = reader.GetOrdinal(name);
        return reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);
    }

    public static long GetInt64(SqlDataReader reader, string name) =>
        reader.GetInt64(reader.GetOrdinal(name));

    public static bool GetBoolean(SqlDataReader reader, string name) =>
        reader.GetBoolean(reader.GetOrdinal(name));

    public static decimal GetDecimal(SqlDataReader reader, string name) =>
        reader.GetDecimal(reader.GetOrdinal(name));

    public static DateOnly GetDateOnly(SqlDataReader reader, string name) =>
        DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal(name)));

    public static DateOnly? GetNullableDateOnly(SqlDataReader reader, string name)
    {
        var ordinal = reader.GetOrdinal(name);
        return reader.IsDBNull(ordinal) ? null : DateOnly.FromDateTime(reader.GetDateTime(ordinal));
    }
}
