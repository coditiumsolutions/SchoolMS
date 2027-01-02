using System.ComponentModel;
using ModelContextProtocol.Server;
using SchoolMS.MCP.Models;
using SchoolMS.MCP.Services;

namespace SchoolMS.MCP.Tools;

[McpServerToolType]
public static class EmployeeTools
{
    [McpServerTool(Name = "GetEmployees", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false),
     Description("Retrieve employee records (EMS staff) in the authenticated tenant scope. CNIC, salary, address, and date of birth are omitted.")]
    public static Task<PagedResult<EmployeeItem>> GetEmployees(
        CatalogService catalog,
        [Description("Optional campus filter. Campus-scoped callers cannot request another campus.")] int? campusId = null,
        [Description("Page number starting at 1.")] int page = 1,
        [Description("Page size. Defaults to 25 and cannot exceed 50.")] int pageSize = 25,
        CancellationToken cancellationToken = default) =>
        McpToolGuard.RunAsync(() => catalog.GetEmployeesAsync(campusId, page, pageSize, cancellationToken));
}
