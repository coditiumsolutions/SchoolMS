using System.ComponentModel;
using ModelContextProtocol.Server;
using SchoolMS.MCP.Models;
using SchoolMS.MCP.Services;

namespace SchoolMS.MCP.Tools;

[McpServerToolType]
public static class StudentTools
{
    [McpServerTool(Name = "GetStudents", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false),
     Description("Retrieve students in the authenticated tenant scope. Optional filters: CampusId, ClassId, and Section. Campus-scoped keys cannot switch campus.")]
    public static Task<PagedResult<StudentListItem>> GetStudents(
        StudentService students,
        [Description("Optional campus filter. Campus-scoped callers cannot request another campus.")] int? campusId = null,
        [Description("Optional class id from the EMS classes table.")] int? classId = null,
        [Description("Optional class section text such as A or B. There is no SectionId in EMS.")] string? section = null,
        [Description("Page number starting at 1.")] int page = 1,
        [Description("Page size. Defaults to 25 and cannot exceed 50.")] int pageSize = 25,
        CancellationToken cancellationToken = default) =>
        McpToolGuard.RunAsync(() => students.GetStudentsAsync(campusId, classId, section, page, pageSize, cancellationToken));

    [McpServerTool(Name = "GetStudentById", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false),
     Description("Retrieve one student by ID if that student belongs to the authenticated tenant scope. Sensitive identity, address, and medical fields are omitted.")]
    public static Task<StudentDetailItem> GetStudentById(
        StudentService students,
        [Description("EMS student id.")] int studentId,
        CancellationToken cancellationToken = default) =>
        McpToolGuard.RunAsync(() => students.GetStudentByIdAsync(studentId, cancellationToken));
}
