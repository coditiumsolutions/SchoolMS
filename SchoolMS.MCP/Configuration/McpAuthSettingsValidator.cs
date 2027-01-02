using Microsoft.Extensions.Options;

namespace SchoolMS.MCP.Configuration;

public sealed class McpAuthSettingsValidator : IValidateOptions<McpAuthSettings>
{
    private static readonly HashSet<string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        "super_admin",
        "campus_admin",
        "module_admin",
        "user"
    };

    private readonly IConfiguration _configuration;

    public McpAuthSettingsValidator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public ValidateOptionsResult Validate(string? name, McpAuthSettings options)
    {
        var errors = new List<string>();
        var hashes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (options.AllowAnonymous)
        {
            if (string.IsNullOrWhiteSpace(options.AnonymousRole) || !AllowedRoles.Contains(options.AnonymousRole.Trim()))
            {
                errors.Add("Anonymous MCP access requires a supported AnonymousRole.");
            }
            else if (!options.AnonymousRole.Equals("super_admin", StringComparison.OrdinalIgnoreCase))
            {
                if (options.AnonymousInstituteId is null or <= 0)
                {
                    errors.Add("Anonymous MCP access must set a positive AnonymousInstituteId.");
                }

                if (options.AnonymousCampusId is null or <= 0)
                {
                    errors.Add("Anonymous MCP access must set a positive AnonymousCampusId.");
                }
            }
        }

        foreach (var keySection in _configuration.GetSection($"{McpAuthSettings.SectionName}:ApiKeys").GetChildren())
        {
            if (!string.IsNullOrWhiteSpace(keySection["Key"]) || !string.IsNullOrWhiteSpace(keySection["ApiKey"]))
            {
                errors.Add($"API key '{keySection["Name"] ?? keySection.Key}' contains a plaintext secret. Store only KeyHash values.");
            }
        }

        for (var i = 0; i < options.ApiKeys.Count; i++)
        {
            var binding = options.ApiKeys[i];
            var label = string.IsNullOrWhiteSpace(binding.Name) ? $"index {i}" : binding.Name;

            if (string.IsNullOrWhiteSpace(binding.Name))
            {
                errors.Add($"API key at index {i} is missing Name.");
            }
            else if (!names.Add(binding.Name.Trim()))
            {
                errors.Add($"Duplicate API key name '{binding.Name}'.");
            }

            if (string.IsNullOrWhiteSpace(binding.KeyHash) || binding.KeyHash.Trim().Length != 64 || !IsHex(binding.KeyHash.Trim()))
            {
                errors.Add($"API key '{label}' must provide a 64-character SHA-256 KeyHash.");
            }
            else if (!hashes.Add(binding.KeyHash.Trim()))
            {
                errors.Add($"Duplicate API key hash for '{label}'.");
            }

            if (string.IsNullOrWhiteSpace(binding.Role) || !AllowedRoles.Contains(binding.Role.Trim()))
            {
                errors.Add($"API key '{label}' has an unsupported Role.");
            }
            else if (binding.Role.Equals("super_admin", StringComparison.OrdinalIgnoreCase))
            {
                if (binding.CampusId is not null)
                {
                    errors.Add($"API key '{label}' is super_admin and must not set CampusId.");
                }
            }
            else
            {
                if (binding.InstituteId is null or <= 0)
                {
                    errors.Add($"API key '{label}' must set a positive InstituteId.");
                }

                if (binding.CampusId is null or <= 0)
                {
                    errors.Add($"API key '{label}' must set a positive CampusId.");
                }
            }
        }

        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }

    private static bool IsHex(string value)
    {
        foreach (var ch in value)
        {
            if (!Uri.IsHexDigit(ch))
            {
                return false;
            }
        }

        return true;
    }
}
