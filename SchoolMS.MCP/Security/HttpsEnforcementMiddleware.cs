using System.Net;
using Microsoft.Extensions.Options;
using SchoolMS.MCP.Configuration;

namespace SchoolMS.MCP.Security;

public sealed class HttpsEnforcementMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IHostEnvironment _environment;
    private readonly IOptions<McpHostSettings> _hostSettings;

    public HttpsEnforcementMiddleware(
        RequestDelegate next,
        IHostEnvironment environment,
        IOptions<McpHostSettings> hostSettings)
    {
        _next = next;
        _environment = environment;
        _hostSettings = hostSettings;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.IsHttps && !IsAllowedHttp(context))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsync("HTTPS is required for the SchoolMS MCP server.");
            return;
        }

        await _next(context);
    }

    private bool IsAllowedHttp(HttpContext context)
    {
        if (_hostSettings.Value.AllowHttp)
        {
            return true;
        }

        if (!_environment.IsDevelopment() || !_hostSettings.Value.AllowHttpOnLoopback)
        {
            return false;
        }

        var remote = context.Connection.RemoteIpAddress;
        return remote is not null && IPAddress.IsLoopback(remote);
    }
}
