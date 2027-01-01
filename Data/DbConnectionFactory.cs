using Microsoft.Data.SqlClient;

namespace SchoolMS.Data;

public sealed class DbConnectionFactory
{
    public string ConnectionString { get; }

    public DbConnectionFactory(IWebHostEnvironment environment, IConfiguration configuration)
    {
        ConnectionString = Load(environment.ContentRootPath, configuration);
    }

    public SqlConnection Create() => new(ConnectionString);

    public static string Load(string contentRoot, IConfiguration? configuration = null)
    {
        var configured = configuration?.GetConnectionString("SchoolMSConnection")
            ?? configuration?.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        var path = Path.Combine(contentRoot, "dbconnection.txt");
        if (!File.Exists(path))
        {
            path = Path.Combine(AppContext.BaseDirectory, "dbconnection.txt");
        }

        if (!File.Exists(path))
        {
            throw new InvalidOperationException("dbconnection.txt was not found in the application root.");
        }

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
            throw new InvalidOperationException("dbconnection.txt is missing Server or Username.");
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
