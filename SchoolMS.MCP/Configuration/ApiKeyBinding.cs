namespace SchoolMS.MCP.Configuration;

public sealed class ApiKeyBinding
{
    public string Name { get; set; } = string.Empty;
    public string KeyHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? InstituteId { get; set; }
    public int? CampusId { get; set; }
    public bool IsEnabled { get; set; } = true;
}
