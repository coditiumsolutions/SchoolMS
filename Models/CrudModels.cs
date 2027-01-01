namespace SchoolMS.Models;

public sealed class CrudRecord
{
    public string Id { get; set; } = string.Empty;
    public Dictionary<string, object?> Values { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> Displays { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public string Display(string column) =>
        Displays.TryGetValue(column, out var display) && !string.IsNullOrWhiteSpace(display)
            ? display
            : Format(Values.GetValueOrDefault(column));

    public string Raw(string column) => Format(Values.GetValueOrDefault(column));

    public static string Format(object? value) => value switch
    {
        null => "",
        DateTime dateTime when dateTime.TimeOfDay == TimeSpan.Zero => dateTime.ToString("yyyy-MM-dd"),
        DateTime dateTime => dateTime.ToString("yyyy-MM-dd HH:mm"),
        TimeSpan time => time.ToString(@"hh\:mm"),
        bool flag => flag ? "Yes" : "No",
        decimal number => number.ToString("0.##"),
        _ => Convert.ToString(value) ?? ""
    };
}

public sealed class CrudListViewModel
{
    public string Table { get; set; } = string.Empty;
    public string ListUrl { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Singular { get; set; } = string.Empty;
    public string? Query { get; set; }
    public int? CampusId { get; set; }
    public int? ClassId { get; set; }
    public bool ReadOnly { get; set; }
    public List<string> Columns { get; set; } = [];
    public List<string> ColumnLabels { get; set; } = [];
    public List<CrudRecord> Records { get; set; } = [];
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Campuses { get; set; } = [];
    public List<EnrollmentClassOption> Classes { get; set; } = [];
}

public sealed class EnrollmentClassOption
{
    public string Value { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int CampusId { get; set; }
}

public sealed class CrudFormViewModel
{
    public string Table { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Singular { get; set; } = string.Empty;
    public string? Id { get; set; }
    public bool IsEdit { get; set; }
    public Dictionary<string, string?> Fields { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>> Lookups { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class CrudDetailsViewModel
{
    public required string Table { get; set; }
    public required string Title { get; set; }
    public required string Singular { get; set; }
    public required CrudRecord Record { get; set; }
    public bool ReadOnly { get; set; }
    public bool HasRelated { get; set; }
}
