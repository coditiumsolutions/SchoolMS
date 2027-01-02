namespace SchoolMS.MCP.Security;

public sealed class TenantQueryGuard
{
    private readonly ITenantContext _tenantContext;

    public TenantQueryGuard(ITenantContext tenantContext)
    {
        _tenantContext = tenantContext;
    }

    public TenantScope Scope => _tenantContext.GetRequiredScope();

    public int? ResolveCampusId(int? requestedCampusId)
    {
        var scope = Scope;
        if (scope.IsSuperAdmin)
        {
            return requestedCampusId is > 0 ? requestedCampusId : scope.CampusId;
        }

        if (requestedCampusId is int campusId && campusId != scope.CampusId)
        {
            throw new UnauthorizedAccessException("CampusId is outside the authenticated tenant scope.");
        }

        return scope.CampusId;
    }

    public int? ResolveInstituteId(int? requestedInstituteId)
    {
        var scope = Scope;
        if (scope.IsSuperAdmin)
        {
            return requestedInstituteId is > 0 ? requestedInstituteId : scope.InstituteId;
        }

        if (requestedInstituteId is int instituteId && instituteId != scope.InstituteId)
        {
            throw new UnauthorizedAccessException("InstituteId is outside the authenticated tenant scope.");
        }

        return scope.InstituteId;
    }

    public void EnsureCampusAccess(int campusId)
    {
        var scope = Scope;
        if (scope.IsSuperAdmin)
        {
            return;
        }

        if (scope.CampusId != campusId)
        {
            throw new UnauthorizedAccessException("The requested campus is outside the authenticated tenant scope.");
        }
    }
}
