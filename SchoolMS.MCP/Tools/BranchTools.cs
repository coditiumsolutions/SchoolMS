using System.ComponentModel;
using ModelContextProtocol.Server;
using SchoolMS.MCP.Models;
using SchoolMS.MCP.Services;

namespace SchoolMS.MCP.Tools;

[McpServerToolType]
public static class BranchTools
{
    [McpServerTool(Name = "GetBranches", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false),
     Description("Retrieve branches (EMS campuses) in the authenticated tenant scope. Campus-scoped keys see only their campus.")]
    public static Task<PagedResult<BranchItem>> GetBranches(
        CatalogService catalog,
        [Description("Optional institute filter. Campus-scoped callers cannot request another institute.")] int? instituteId = null,
        [Description("Optional campus filter. Campus-scoped callers cannot request another campus.")] int? campusId = null,
        [Description("Page number starting at 1.")] int page = 1,
        [Description("Page size. Defaults to 25 and cannot exceed 50.")] int pageSize = 25,
        CancellationToken cancellationToken = default) =>
        McpToolGuard.RunAsync(() => catalog.GetBranchesAsync(instituteId, campusId, page, pageSize, cancellationToken));

    [McpServerTool(Name = "CreateCampus", ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false),
     Description("Create a campus for an EMS institute. Campus-scoped callers create the campus in their own institute. Name and Code are required. Code must be unique within the institute.")]
    public static Task<CampusItem> CreateCampus(
        CatalogService catalog,
        [Description("Campus name. Required, up to 150 characters.")] string name,
        [Description("Campus code. Required, up to 20 characters, unique within the institute.")] string code,
        [Description("Optional institute id. Campus-scoped callers cannot create a campus for another institute. Super admin callers must supply this.")] int? instituteId = null,
        [Description("Optional principal name, up to 100 characters.")] string? principalName = null,
        [Description("Optional phone number, up to 20 characters.")] string? phone = null,
        [Description("Optional email address, up to 120 characters.")] string? email = null,
        [Description("Optional street address, up to 255 characters.")] string? address = null,
        [Description("Optional city, up to 80 characters.")] string? city = null,
        [Description("Whether the campus is active. Defaults to true.")] bool isActive = true,
        CancellationToken cancellationToken = default) =>
        McpToolGuard.RunAsync(() => catalog.CreateCampusAsync(
            instituteId,
            name,
            code,
            principalName,
            phone,
            email,
            address,
            city,
            isActive,
            cancellationToken));
}
