using System.Security.Claims;
using Microsoft.Extensions.Options;
using SchoolMS.MCP.Configuration;

namespace SchoolMS.MCP.Security;

public sealed class TenantContext : ITenantContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IOptionsMonitor<McpAuthSettings> _authSettings;

    public TenantContext(
        IHttpContextAccessor httpContextAccessor,
        IOptionsMonitor<McpAuthSettings> authSettings)
    {
        _httpContextAccessor = httpContextAccessor;
        _authSettings = authSettings;
    }

    public TenantScope GetRequiredScope()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
        {
            return GetAnonymousScope();
        }

        var role = user.FindFirstValue(ClaimTypes.Role)
            ?? throw new UnauthorizedAccessException("MCP caller role is missing.");
        var keyName = user.FindFirstValue(ApiKeyAuthenticationDefaults.KeyNameClaim)
            ?? user.Identity.Name
            ?? throw new UnauthorizedAccessException("MCP caller identity is missing.");

        int? instituteId = ParseOptionalId(user.FindFirstValue(ApiKeyAuthenticationDefaults.InstituteIdClaim));
        int? campusId = ParseOptionalId(user.FindFirstValue(ApiKeyAuthenticationDefaults.CampusIdClaim));

        if (!role.Equals("super_admin", StringComparison.OrdinalIgnoreCase) && (instituteId is null || campusId is null))
        {
            throw new UnauthorizedAccessException("Campus-scoped MCP caller is missing tenant claims.");
        }

        return new TenantScope(keyName, role, instituteId, campusId);
    }

    private TenantScope GetAnonymousScope()
    {
        var settings = _authSettings.CurrentValue;
        if (!settings.AllowAnonymous)
        {
            throw new UnauthorizedAccessException("MCP caller is not authenticated.");
        }

        var role = settings.AnonymousRole?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(role))
        {
            throw new UnauthorizedAccessException("Anonymous MCP role is missing.");
        }

        if (!role.Equals("super_admin", StringComparison.OrdinalIgnoreCase)
            && (settings.AnonymousInstituteId is null or <= 0 || settings.AnonymousCampusId is null or <= 0))
        {
            throw new UnauthorizedAccessException("Anonymous MCP caller is missing tenant scope.");
        }

        var name = string.IsNullOrWhiteSpace(settings.AnonymousName) ? "anonymous" : settings.AnonymousName.Trim();
        return new TenantScope(name, role, settings.AnonymousInstituteId, settings.AnonymousCampusId);
    }

    private static int? ParseOptionalId(string? value) =>
        int.TryParse(value, out var parsed) && parsed > 0 ? parsed : null;
}
