namespace SchoolMS.MCP.Configuration;

public sealed class DatabaseSettings
{
    public const string SectionName = "Database";
    public const string ConnectionStringName = "SchoolMSConnection";

    public int CommandTimeoutSeconds { get; set; } = 15;
    public int DefaultPageSize { get; set; } = 25;
    public int MaxPageSize { get; set; } = 50;
}
