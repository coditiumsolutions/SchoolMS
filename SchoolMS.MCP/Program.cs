using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Options;
using ModelContextProtocol.AspNetCore;
using SchoolMS.MCP.Configuration;
using SchoolMS.MCP.Security;
using SchoolMS.MCP.Services;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets(typeof(Program).Assembly, optional: true);
}

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});

builder.Services.AddHttpContextAccessor();
builder.Services.Configure<McpHostSettings>(builder.Configuration.GetSection(McpHostSettings.SectionName));
builder.Services.Configure<DatabaseSettings>(builder.Configuration.GetSection(DatabaseSettings.SectionName));
builder.Services.AddSingleton<IValidateOptions<McpAuthSettings>, McpAuthSettingsValidator>();
builder.Services.AddOptions<McpAuthSettings>()
    .Bind(builder.Configuration.GetSection(McpAuthSettings.SectionName))
    .ValidateOnStart();

builder.Services
    .AddAuthentication(ApiKeyAuthenticationDefaults.Scheme)
    .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(ApiKeyAuthenticationDefaults.Scheme, _ => { });
builder.Services.AddAuthorization();
builder.Services.AddScoped<ITenantContext, TenantContext>();
builder.Services.AddScoped<TenantQueryGuard>();
builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<FeeService>();
builder.Services.AddScoped<CatalogService>();

var allowAnonymous = builder.Configuration.GetValue("McpAuth:AllowAnonymous", false);
var mcpServer = builder.Services.AddMcpServer()
    .WithHttpTransport(options =>
    {
        options.SessionMode = HttpServerSessionMode.Stateless;
    });
if (!allowAnonymous)
{
    mcpServer.AddAuthorizationFilters();
}

mcpServer
    .WithToolsFromAssembly()
    .WithResourcesFromAssembly()
    .WithPromptsFromAssembly();

var app = builder.Build();

app.UseForwardedHeaders();

var mcpHost = app.Services.GetRequiredService<IOptions<McpHostSettings>>().Value;
if (!app.Environment.IsDevelopment() && !mcpHost.AllowHttp)
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseMiddleware<HttpsEnforcementMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.Use(async (context, next) =>
{
    await next();
    if (context.Request.Path.StartsWithSegments("/mcp"))
    {
        var logger = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("SchoolMS.MCP");
        logger.LogInformation(
            "MCP {Method} {Path} completed with {StatusCode} for caller {Caller}.",
            context.Request.Method,
            context.Request.Path.Value,
            context.Response.StatusCode,
            context.User.Identity?.IsAuthenticated == true ? context.User.Identity.Name : "anonymous");
    }
});

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "SchoolMS.MCP" }))
    .AllowAnonymous();

if (allowAnonymous)
{
    app.MapMcp("/mcp").AllowAnonymous();
}
else
{
    app.MapMcp("/mcp").RequireAuthorization();
}

app.Run();

public partial class Program;
