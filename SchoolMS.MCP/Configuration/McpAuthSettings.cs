namespace SchoolMS.MCP.Configuration;

public sealed class McpAuthSettings
{
    public const string SectionName = "McpAuth";

    public bool AllowAnonymous { get; set; }

    public string AnonymousName { get; set; } = "anonymous";

    public string AnonymousRole { get; set; } = "campus_admin";

    public int? AnonymousInstituteId { get; set; }

    public int? AnonymousCampusId { get; set; }

    public List<ApiKeyBinding> ApiKeys { get; set; } = [];
}
