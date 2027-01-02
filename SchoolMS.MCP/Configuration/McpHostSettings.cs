namespace SchoolMS.MCP.Configuration;

public sealed class McpHostSettings
{
    public const string SectionName = "Mcp";

    public bool AllowHttpOnLoopback { get; set; } = true;

    public bool AllowHttp { get; set; }
}
