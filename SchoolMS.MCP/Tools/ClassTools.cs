using System.ComponentModel;
using ModelContextProtocol.Server;
using SchoolMS.MCP.Models;
using SchoolMS.MCP.Services;

namespace SchoolMS.MCP.Tools;

[McpServerToolType]
public static class ClassTools
{
    [McpServerTool(Name = "GetClasses", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false),
     Description("Retrieve classes in the authenticated tenant scope. Optional filters: CampusId and Section.")]
    public static Task<PagedResult<ClassItem>> GetClasses(
        CatalogService catalog,
        [Description("Optional campus filter. Campus-scoped callers cannot request another campus.")] int? campusId = null,
        [Description("Optional class section text such as A or B.")] string? section = null,
        [Description("Page number starting at 1.")] int page = 1,
        [Description("Page size. Defaults to 25 and cannot exceed 50.")] int pageSize = 25,
        CancellationToken cancellationToken = default) =>
        McpToolGuard.RunAsync(() => catalog.GetClassesAsync(campusId, section, page, pageSize, cancellationToken));

    [McpServerTool(Name = "GetSections", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false),
     Description("Retrieve class sections in the authenticated tenant scope. EMS stores section as text on classes; there is no SectionId. Optional filter: ClassId.")]
    public static Task<PagedResult<SectionItem>> GetSections(
        CatalogService catalog,
        [Description("Optional campus filter. Campus-scoped callers cannot request another campus.")] int? campusId = null,
        [Description("Optional class id. When set, returns the section for that class.")] int? classId = null,
        [Description("Page number starting at 1.")] int page = 1,
        [Description("Page size. Defaults to 25 and cannot exceed 50.")] int pageSize = 25,
        CancellationToken cancellationToken = default) =>
        McpToolGuard.RunAsync(() => catalog.GetSectionsAsync(campusId, classId, page, pageSize, cancellationToken));

    [McpServerTool(Name = "GetSubjects", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false),
     Description("Retrieve subjects in the authenticated tenant scope. Optional filters: CampusId, ClassId, and Section.")]
    public static Task<PagedResult<SubjectItem>> GetSubjects(
        CatalogService catalog,
        [Description("Optional campus filter. Campus-scoped callers cannot request another campus.")] int? campusId = null,
        [Description("Optional class id.")] int? classId = null,
        [Description("Optional class section text such as A or B.")] string? section = null,
        [Description("Page number starting at 1.")] int page = 1,
        [Description("Page size. Defaults to 25 and cannot exceed 50.")] int pageSize = 25,
        CancellationToken cancellationToken = default) =>
        McpToolGuard.RunAsync(() => catalog.GetSubjectsAsync(campusId, classId, section, page, pageSize, cancellationToken));
}
