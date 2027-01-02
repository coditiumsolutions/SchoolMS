namespace SchoolMS.MCP.Security;

public sealed record TenantScope(
    string KeyName,
    string Role,
    int? InstituteId,
    int? CampusId)
{
    public bool IsSuperAdmin => Role.Equals("super_admin", StringComparison.OrdinalIgnoreCase);
    public bool IsCampusScoped => !IsSuperAdmin;
}
