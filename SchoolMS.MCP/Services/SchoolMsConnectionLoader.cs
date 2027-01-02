using Microsoft.Data.SqlClient;

namespace SchoolMS.MCP.Services;

internal static class SchoolMsConnectionLoader
{
    public static string? TryLoad(IHostEnvironment environment)
    {
        foreach (var path in CandidatePaths(environment.ContentRootPath))
        {
            if (File.Exists(path))
            {
                return Load(path);
            }
        }

        return null;
    }

    private static IEnumerable<string> CandidatePaths(string contentRoot)
    {
        yield return Path.Combine(contentRoot, "dbconnection.txt");
        yield return Path.GetFullPath(Path.Combine(contentRoot, "..", "dbconnection.txt"));
        yield return Path.Combine(AppContext.BaseDirectory, "dbconnection.txt");
    }

    private static string Load(string path)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var raw in File.ReadAllLines(path))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#') || line.StartsWith("//"))
            {
                continue;
            }

            if (!line.Contains('=') && line.Contains("Server=", StringComparison.OrdinalIgnoreCase))
            {
                return line;
            }

            var separator = line.IndexOf('=');
            if (separator <= 0)
            {
                continue;
            }

            values[line[..separator].Trim()] = line[(separator + 1)..].Trim();
        }

        if (values.TryGetValue("ConnectionString", out var full) && !string.IsNullOrWhiteSpace(full))
        {
            return full;
        }

        var builder = new SqlConnectionStringBuilder
        {
            DataSource = First(values, "Server", "Data Source", "Host"),
            InitialCatalog = First(values, "Database", "Initial Catalog") ?? "EMS",
            UserID = First(values, "Username", "User Id", "UserID", "Uid"),
            Password = First(values, "Password", "Pwd"),
            TrustServerCertificate = ParseBool(First(values, "TrustServerCertificate"), true),
            Encrypt = ParseBool(First(values, "Encrypt"), true)
        };

        if (string.IsNullOrWhiteSpace(builder.DataSource) || string.IsNullOrWhiteSpace(builder.UserID))
        {
            throw new InvalidOperationException("SchoolMS dbconnection.txt is missing Server or Username.");
        }

        return builder.ConnectionString;
    }

    private static string? First(Dictionary<string, string> values, params string[] keys)
    {
        foreach (var key in keys)
        {
            if (values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        return null;
    }

    private static bool ParseBool(string? value, bool fallback) =>
        bool.TryParse(value, out var parsed) ? parsed : fallback;
}
