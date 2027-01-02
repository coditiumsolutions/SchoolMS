using SchoolMS.MCP.Configuration;

namespace SchoolMS.MCP.Models;

public static class QueryPaging
{
    public static (int Page, int PageSize, int Offset) Normalize(int page, int pageSize, DatabaseSettings settings)
    {
        if (page < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "Page must be 1 or greater.");
        }

        var resolvedPageSize = pageSize <= 0 ? settings.DefaultPageSize : pageSize;
        if (resolvedPageSize > settings.MaxPageSize)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), $"PageSize cannot exceed {settings.MaxPageSize}.");
        }

        return (page, resolvedPageSize, (page - 1) * resolvedPageSize);
    }

    public static int? OptionalId(int? value, string name)
    {
        if (value is null)
        {
            return null;
        }

        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(name, $"{name} must be a positive integer.");
        }

        return value;
    }

    public static int RequiredId(int value, string name)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(name, $"{name} must be a positive integer.");
        }

        return value;
    }

    public static string? OptionalSection(string? section)
    {
        if (string.IsNullOrWhiteSpace(section))
        {
            return null;
        }

        var trimmed = section.Trim();
        if (trimmed.Length > 10)
        {
            throw new ArgumentOutOfRangeException(nameof(section), "Section cannot exceed 10 characters.");
        }

        return trimmed;
    }
}
