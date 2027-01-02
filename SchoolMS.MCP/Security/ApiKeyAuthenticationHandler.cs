using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using SchoolMS.MCP.Configuration;

namespace SchoolMS.MCP.Security;

public sealed class ApiKeyAuthenticationHandler : AuthenticationHandler<ApiKeyAuthenticationOptions>
{
    private readonly IOptionsMonitor<McpAuthSettings> _authSettings;

    public ApiKeyAuthenticationHandler(
        IOptionsMonitor<ApiKeyAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IOptionsMonitor<McpAuthSettings> authSettings)
        : base(options, logger, encoder)
    {
        _authSettings = authSettings;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var presented = ReadPresentedKey();
        if (string.IsNullOrWhiteSpace(presented))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var match = _authSettings.CurrentValue.ApiKeys.FirstOrDefault(binding =>
            binding.IsEnabled && ApiKeyHasher.Matches(presented, binding.KeyHash));

        if (match is null)
        {
            if (_authSettings.CurrentValue.AllowAnonymous)
            {
                Logger.LogWarning("Ignoring an unrecognized MCP credential because anonymous access is enabled.");
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            Logger.LogWarning("MCP API key authentication failed.");
            return Task.FromResult(AuthenticateResult.Fail("Invalid API key."));
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, match.Name),
            new(ClaimTypes.Role, match.Role.Trim()),
            new(ApiKeyAuthenticationDefaults.KeyNameClaim, match.Name)
        };

        if (match.InstituteId is int instituteId)
        {
            claims.Add(new Claim(ApiKeyAuthenticationDefaults.InstituteIdClaim, instituteId.ToString()));
        }

        if (match.CampusId is int campusId)
        {
            claims.Add(new Claim(ApiKeyAuthenticationDefaults.CampusIdClaim, campusId.ToString()));
        }

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name);
        Logger.LogInformation("MCP API key authenticated for caller {Caller} with role {Role}.", match.Name, match.Role);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        if (!_authSettings.CurrentValue.AllowAnonymous)
        {
            Response.Headers.WWWAuthenticate = "ApiKey realm=\"SchoolMS.MCP\"";
        }

        return Task.CompletedTask;
    }

    private string? ReadPresentedKey()
    {
        var authorization = Request.Headers.Authorization.ToString();
        if (authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return authorization["Bearer ".Length..].Trim();
        }

        if (Request.Headers.TryGetValue(ApiKeyAuthenticationDefaults.HeaderName, out var headerValues))
        {
            return headerValues.ToString().Trim();
        }

        return null;
    }
}
