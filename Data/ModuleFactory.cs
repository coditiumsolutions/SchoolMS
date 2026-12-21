using SchoolMS.Models;

namespace SchoolMS.Data;

public static class ModuleFactory
{
    public static ModuleRow Row(int id, Dictionary<string, string> values, params string[] cells) => new()
    {
        Id = id.ToString(),
        Values = values,
        Cells = [.. cells]
    };

    public static FormField Field(string name, string label, string type = "text", bool required = true, params string[] options) => new()
    {
        Name = name,
        Label = label,
        Type = type,
        Required = required,
        Options = [.. options]
    };

    public static FilterField Filter(string name, string label, params string[] options) => new()
    {
        Name = name,
        Label = label,
        Options = [.. options]
    };

    public static ModulePageViewModel Page(
        string key,
        string title,
        string subtitle,
        string icon,
        string group,
        string dashboardUrl,
        string[] columns,
        IEnumerable<ModuleRow> rows,
        FormField[] fields,
        FilterField[]? filters = null,
        bool showAdd = true,
        bool allowEdit = true,
        bool allowDelete = true,
        string addText = "Add New")
    {
        return new ModulePageViewModel
        {
            Key = key,
            Title = title,
            Subtitle = subtitle,
            Icon = icon,
            SearchPlaceholder = $"Search {title.ToLowerInvariant()}...",
            ShowAddButton = showAdd,
            AddButtonText = addText,
            ShowActions = true,
            AllowEdit = allowEdit,
            AllowDelete = allowDelete,
            Breadcrumbs =
            [
                new BreadcrumbItem { Text = "Dashboard", Url = dashboardUrl },
                new BreadcrumbItem { Text = group },
                new BreadcrumbItem { Text = title }
            ],
            Columns = [.. columns],
            Rows = rows.ToList(),
            FormFields = [.. fields],
            Filters = filters?.ToList() ?? []
        };
    }
}
