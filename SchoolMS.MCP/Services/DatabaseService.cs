using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SchoolMS.MCP.Configuration;

namespace SchoolMS.MCP.Services;

public sealed class DatabaseService
{
    private readonly string? _readConnectionString;
    private readonly string? _writeConnectionString;
    private readonly DatabaseSettings _settings;
    private readonly ILogger<DatabaseService> _logger;

    public DatabaseService(
        IConfiguration configuration,
        IHostEnvironment environment,
        IOptions<DatabaseSettings> settings,
        ILogger<DatabaseService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
        var connectionString = ResolveConnectionString(configuration, environment);
        _readConnectionString = WithIntent(connectionString, ApplicationIntent.ReadOnly);
        _writeConnectionString = WithIntent(connectionString, ApplicationIntent.ReadWrite);
    }

    public DatabaseSettings Settings => _settings;

    public Task<SqlConnection> OpenAsync(CancellationToken cancellationToken) =>
        OpenAsync(_readConnectionString, cancellationToken);

    public Task<SqlConnection> OpenWriteAsync(CancellationToken cancellationToken) =>
        OpenAsync(_writeConnectionString, cancellationToken);

    private async Task<SqlConnection> OpenAsync(string? connectionString, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "MCP database connection is not configured. Set ConnectionStrings:SchoolMSConnection or use the SchoolMS dbconnection.txt file.");
        }

        var connection = new SqlConnection(connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogInformation("MCP SQL connection opened to the configured SchoolMS database.");
            return connection;
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }

    public async Task<int> ExecuteScalarIntAsync(
        string sql,
        Action<SqlParameterCollection> bind,
        CancellationToken cancellationToken)
    {
        await using var connection = await OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var command = CreateCommand(connection, sql, bind);
        var result = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        return result is null or DBNull ? 0 : Convert.ToInt32(result);
    }

    public async Task<IReadOnlyList<T>> QueryAsync<T>(
        string sql,
        Action<SqlParameterCollection> bind,
        Func<SqlDataReader, T> map,
        CancellationToken cancellationToken)
    {
        await using var connection = await OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var command = CreateCommand(connection, sql, bind);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        var items = new List<T>();
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            items.Add(map(reader));
        }

        return items;
    }

    public async Task<T?> QuerySingleAsync<T>(
        string sql,
        Action<SqlParameterCollection> bind,
        Func<SqlDataReader, T> map,
        CancellationToken cancellationToken)
        where T : class
    {
        var items = await QueryAsync(sql, bind, map, cancellationToken).ConfigureAwait(false);
        return items.Count == 0 ? null : items[0];
    }

    public async Task<int> ExecuteWriteScalarIntAsync(
        string sql,
        Action<SqlParameterCollection> bind,
        CancellationToken cancellationToken)
    {
        await using var connection = await OpenWriteAsync(cancellationToken).ConfigureAwait(false);
        await using var command = CreateCommand(connection, sql, bind);
        var result = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        if (result is null or DBNull)
        {
            throw new InvalidOperationException("The campus insert did not return a new campus id.");
        }

        return Convert.ToInt32(result);
    }

    private SqlCommand CreateCommand(SqlConnection connection, string sql, Action<SqlParameterCollection> bind)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        command.CommandTimeout = Math.Clamp(_settings.CommandTimeoutSeconds, 5, 60);
        bind(command.Parameters);
        return command;
    }

    private string? ResolveConnectionString(IConfiguration configuration, IHostEnvironment environment)
    {
        var configured = NormalizeConnectionString(configuration.GetConnectionString(DatabaseSettings.ConnectionStringName));
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        if (!environment.IsDevelopment())
        {
            return null;
        }

        var fromSchoolMs = SchoolMsConnectionLoader.TryLoad(environment);
        if (string.IsNullOrWhiteSpace(fromSchoolMs))
        {
            return null;
        }

        _logger.LogInformation("MCP is using the same dbconnection.txt database as SchoolMS.");
        return NormalizeConnectionString(fromSchoolMs);
    }

    private static string? NormalizeConnectionString(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw) || raw.Contains("YOUR_", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        SqlConnectionStringBuilder builder;
        try
        {
            builder = new SqlConnectionStringBuilder(raw);
        }
        catch (ArgumentException)
        {
            throw new InvalidOperationException("The SchoolMS database connection string is not valid.");
        }

        return builder.ConnectionString;
    }

    private static string? WithIntent(string? connectionString, ApplicationIntent intent)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return null;
        }

        var builder = new SqlConnectionStringBuilder(connectionString)
        {
            ApplicationIntent = intent
        };
        return builder.ConnectionString;
    }
}
