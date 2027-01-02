namespace SchoolMS.MCP.Security;

public static class ApiKeyAuthenticationDefaults
{
    public const string Scheme = "ApiKey";
    public const string HeaderName = "X-Api-Key";
    public const string InstituteIdClaim = "institute_id";
    public const string CampusIdClaim = "campus_id";
    public const string KeyNameClaim = "mcp_key_name";
}
