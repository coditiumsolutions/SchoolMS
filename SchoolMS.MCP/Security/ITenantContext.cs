namespace SchoolMS.MCP.Security;

public interface ITenantContext
{
    TenantScope GetRequiredScope();
}
