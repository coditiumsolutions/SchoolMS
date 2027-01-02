using System.ComponentModel;
using ModelContextProtocol.Server;
using SchoolMS.MCP.Models;
using SchoolMS.MCP.Services;

namespace SchoolMS.MCP.Tools;

[McpServerToolType]
public static class FeeTools
{
    [McpServerTool(Name = "GetStudentFees", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false),
     Description("Retrieve fee records for one student if that student belongs to the authenticated tenant scope. Paid and unpaid balances are derived from received payments.")]
    public static Task<PagedResult<FeeItem>> GetStudentFees(
        FeeService fees,
        [Description("EMS student id.")] int studentId,
        [Description("Page number starting at 1.")] int page = 1,
        [Description("Page size. Defaults to 25 and cannot exceed 50.")] int pageSize = 25,
        CancellationToken cancellationToken = default) =>
        McpToolGuard.RunAsync(() => fees.GetStudentFeesAsync(studentId, page, pageSize, cancellationToken));

    [McpServerTool(Name = "GetUnpaidFees", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false),
     Description("Retrieve unpaid fee records in the authenticated tenant scope. EMS fees have no status column; unpaid means received payments are less than amount - discount + fine. Optional filters: CampusId, ClassId, Section, and StudentId.")]
    public static Task<PagedResult<FeeItem>> GetUnpaidFees(
        FeeService fees,
        [Description("Optional campus filter. Campus-scoped callers cannot request another campus.")] int? campusId = null,
        [Description("Optional class id.")] int? classId = null,
        [Description("Optional class section text such as A or B.")] string? section = null,
        [Description("Optional student id.")] int? studentId = null,
        [Description("Page number starting at 1.")] int page = 1,
        [Description("Page size. Defaults to 25 and cannot exceed 50.")] int pageSize = 25,
        CancellationToken cancellationToken = default) =>
        McpToolGuard.RunAsync(() => fees.GetUnpaidFeesAsync(campusId, classId, section, studentId, page, pageSize, cancellationToken));
}
