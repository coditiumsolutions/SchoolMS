using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolMS.Data;
using SchoolMS.Models;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class RecordsController : Controller
{
    private readonly CrudRepository _crud;

    public RecordsController(CrudRepository crud)
    {
        _crud = crud;
    }

    public Task<IActionResult> Index(string table, string? q, int? campusId, int? classId) =>
        ListAsync(table, q, campusId, classId, inactiveStudentsOnly: false);

    public Task<IActionResult> Inactive(string table, string? q, int? campusId, int? classId)
    {
        if (!table.Equals("students", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult<IActionResult>(NotFound());
        }

        return ListAsync(table, q, campusId, classId, inactiveStudentsOnly: true);
    }

    private async Task<IActionResult> ListAsync(string table, string? q, int? campusId, int? classId, bool inactiveStudentsOnly)
    {
        var schema = SchemaCatalog.Get(table);
        if (schema is null) return NotFound();

        var title = inactiveStudentsOnly ? "Inactive Students" : schema.Name.Equals("students", StringComparison.OrdinalIgnoreCase) ? "All Students" : schema.Title;
        var listUrl = inactiveStudentsOnly ? "/Admin/students/Inactive" : "/Admin/" + schema.Name;
        SetPage(schema, title);
        if (inactiveStudentsOnly)
        {
            ViewData["ActiveMenu"] = "inactive_students";
        }

        try
        {
            var listColumns = schema.Columns.Where(c => c.ShowOnList).ToList();
            var model = new CrudListViewModel
            {
                Table = schema.Name,
                ListUrl = listUrl,
                Title = title,
                Singular = schema.Singular,
                Query = q,
                CampusId = campusId,
                ClassId = classId,
                ReadOnly = schema.ReadOnly,
                Columns = listColumns.Select(c => c.Name).ToList(),
                ColumnLabels = listColumns.Select(DisplayLabel).ToList(),
                Records = await _crud.GetAllAsync(schema, q, campusId, classId, inactiveStudentsOnly)
            };
            await FillListFiltersAsync(schema, model);
            return View("~/Areas/Admin/Views/Records/Index.cshtml", model);
        }
        catch (Exception ex)
        {
            ViewData["Error"] = "Unable to load " + title.ToLowerInvariant() + " from the database. " + ex.Message;
            var model = new CrudListViewModel
            {
                Table = schema.Name,
                ListUrl = listUrl,
                Title = title,
                Singular = schema.Singular,
                Query = q,
                CampusId = campusId,
                ClassId = classId,
                ReadOnly = schema.ReadOnly
            };
            try { await FillListFiltersAsync(schema, model); } catch { }
            return View("~/Areas/Admin/Views/Records/Index.cshtml", model);
        }
    }

    public async Task<IActionResult> Details(string table, string id)
    {
        var schema = SchemaCatalog.Get(table);
        if (schema is null) return NotFound();
        SetPage(schema, schema.Singular + " Details");
        var record = await _crud.GetByIdAsync(schema, id);
        if (record is null) return NotFound();
        return View("~/Areas/Admin/Views/Records/Details.cshtml", new CrudDetailsViewModel
        {
            Table = schema.Name,
            Title = schema.Title,
            Singular = schema.Singular,
            Record = record,
            ReadOnly = schema.ReadOnly
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create(string table)
    {
        var schema = SchemaCatalog.Get(table);
        if (schema is null || schema.ReadOnly) return NotFound();
        SetPage(schema, "Add " + schema.Singular);
        if (schema.Name.Equals("students", StringComparison.OrdinalIgnoreCase))
        {
            ViewData["ActiveMenu"] = "add_student";
        }
        return View("~/Areas/Admin/Views/Records/Create.cshtml", await BuildFormAsync(schema, null, isEdit: false));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string table, CrudFormViewModel model)
    {
        var schema = SchemaCatalog.Get(table);
        if (schema is null || schema.ReadOnly) return NotFound();
        SetPage(schema, "Add " + schema.Singular);
        if (schema.Name.Equals("students", StringComparison.OrdinalIgnoreCase))
        {
            ViewData["ActiveMenu"] = "add_student";
        }
        model.Table = schema.Name;
        model.Title = schema.Title;
        model.Singular = schema.Singular;
        model.IsEdit = false;
        ModelState.Remove(nameof(model.Table));
        ModelState.Remove(nameof(model.Title));
        ModelState.Remove(nameof(model.Singular));
        await ValidateAsync(schema, model, isEdit: false);
        if (!ModelState.IsValid)
        {
            await FillLookupsAsync(schema, model);
            return View("~/Areas/Admin/Views/Records/Create.cshtml", model);
        }

        try
        {
            var id = await _crud.CreateAsync(schema, model.Fields);
            TempData["Success"] = schema.Singular + " created successfully.";
            return RedirectToAction(nameof(Details), new { table = schema.Name, id });
        }
        catch (SqlException ex)
        {
            ModelState.AddModelError(string.Empty, FriendlySqlError(schema, ex));
            await FillLookupsAsync(schema, model);
            return View("~/Areas/Admin/Views/Records/Create.cshtml", model);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await FillLookupsAsync(schema, model);
            return View("~/Areas/Admin/Views/Records/Create.cshtml", model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string table, string id)
    {
        var schema = SchemaCatalog.Get(table);
        if (schema is null || schema.ReadOnly) return NotFound();
        SetPage(schema, "Edit " + schema.Singular);
        var record = await _crud.GetByIdAsync(schema, id);
        if (record is null) return NotFound();
        return View("~/Areas/Admin/Views/Records/Edit.cshtml", await BuildFormAsync(schema, record, isEdit: true));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string table, string id, CrudFormViewModel model)
    {
        var schema = SchemaCatalog.Get(table);
        if (schema is null || schema.ReadOnly) return NotFound();
        SetPage(schema, "Edit " + schema.Singular);
        model.Table = schema.Name;
        model.Title = schema.Title;
        model.Singular = schema.Singular;
        model.Id = id;
        model.IsEdit = true;
        ModelState.Remove(nameof(model.Table));
        ModelState.Remove(nameof(model.Title));
        ModelState.Remove(nameof(model.Singular));
        await ValidateAsync(schema, model, isEdit: true);
        if (!ModelState.IsValid)
        {
            await FillLookupsAsync(schema, model);
            return View("~/Areas/Admin/Views/Records/Edit.cshtml", model);
        }

        try
        {
            await _crud.UpdateAsync(schema, id, model.Fields);
            TempData["Success"] = schema.Singular + " updated successfully.";
            return RedirectToAction(nameof(Details), new { table = schema.Name, id });
        }
        catch (SqlException ex)
        {
            ModelState.AddModelError(string.Empty, FriendlySqlError(schema, ex));
            await FillLookupsAsync(schema, model);
            return View("~/Areas/Admin/Views/Records/Edit.cshtml", model);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await FillLookupsAsync(schema, model);
            return View("~/Areas/Admin/Views/Records/Edit.cshtml", model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(string table, string id)
    {
        var schema = SchemaCatalog.Get(table);
        if (schema is null || schema.ReadOnly) return NotFound();
        SetPage(schema, "Delete " + schema.Singular);
        var record = await _crud.GetByIdAsync(schema, id);
        if (record is null) return NotFound();
        return View("~/Areas/Admin/Views/Records/Delete.cshtml", new CrudDetailsViewModel
        {
            Table = schema.Name,
            Title = schema.Title,
            Singular = schema.Singular,
            Record = record,
            HasRelated = await _crud.HasRelatedRecordsAsync(schema, id)
        });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string table, string id)
    {
        var schema = SchemaCatalog.Get(table);
        if (schema is null || schema.ReadOnly) return NotFound();
        var record = await _crud.GetByIdAsync(schema, id);
        if (record is null) return NotFound();

        if (await _crud.HasRelatedRecordsAsync(schema, id))
        {
            TempData["Error"] = "This " + schema.Singular.ToLowerInvariant() + " cannot be deleted because related records exist.";
            return RedirectToAction(nameof(Delete), new { table = schema.Name, id });
        }

        try
        {
            await _crud.DeleteAsync(schema, id);
            TempData["Success"] = schema.Singular + " deleted successfully.";
            return RedirectToAction(nameof(Index), new { table = schema.Name });
        }
        catch (SqlException)
        {
            TempData["Error"] = "This " + schema.Singular.ToLowerInvariant() + " cannot be deleted because related records exist.";
            return RedirectToAction(nameof(Delete), new { table = schema.Name, id });
        }
    }

    private async Task<CrudFormViewModel> BuildFormAsync(SchemaTable schema, CrudRecord? record, bool isEdit)
    {
        var model = new CrudFormViewModel
        {
            Table = schema.Name,
            Title = schema.Title,
            Singular = schema.Singular,
            Id = record?.Id,
            IsEdit = isEdit
        };

        foreach (var column in schema.Columns.Where(c => !c.HideOnForm || (c.IsPrimaryKey && !c.IsIdentity)))
        {
            if (column.HideOnForm && !(column.IsPrimaryKey && schema.CompositeKey)) continue;
            if (record is null)
            {
                model.Fields[column.Name] = DefaultFormValue(column);
            }
            else if (column.IsPassword)
            {
                model.Fields[column.Name] = "";
            }
            else
            {
                model.Fields[column.Name] = FormValue(column, record.Values.GetValueOrDefault(column.Name));
            }
        }

        await FillLookupsAsync(schema, model);
        return model;
    }

    private async Task FillLookupsAsync(SchemaTable schema, CrudFormViewModel model)
    {
        foreach (var column in schema.Columns.Where(c => c.FkTable is not null && !c.HideOnForm))
        {
            model.Lookups[column.Name] = await _crud.GetLookupAsync(column.FkTable!, model.Fields.GetValueOrDefault(column.Name));
        }
    }

    private Task ValidateAsync(SchemaTable schema, CrudFormViewModel model, bool isEdit)
    {
        foreach (var column in schema.Columns)
        {
            if (column.HideOnForm && !(column.IsPrimaryKey && !column.IsIdentity)) continue;
            if (column.IsIdentity || column.IsComputed) continue;
            if (column.Name is "CreatedAt" or "LastLoginAt") continue;

            var value = model.Fields.GetValueOrDefault(column.Name);
            if (column.IsPassword)
            {
                if (!isEdit && string.IsNullOrWhiteSpace(value))
                {
                    ModelState.AddModelError("Fields[" + column.Name + "]", "Password is required.");
                }
                continue;
            }

            if (!column.IsNullable && string.IsNullOrWhiteSpace(value) && column.ClrKind != "bool")
            {
                ModelState.AddModelError("Fields[" + column.Name + "]", DisplayLabel(column) + " is required.");
            }

            if (!string.IsNullOrWhiteSpace(value) && column.MaxLength is > 0 && value.Trim().Length > column.MaxLength)
            {
                ModelState.AddModelError("Fields[" + column.Name + "]", DisplayLabel(column) + " cannot exceed " + column.MaxLength + " characters.");
            }

            if (!string.IsNullOrWhiteSpace(value) && column.Options.Length > 0 &&
                !column.Options.Contains(value.Trim(), StringComparer.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("Fields[" + column.Name + "]", "Select a valid " + DisplayLabel(column).ToLowerInvariant() + ".");
            }
        }

        return Task.CompletedTask;
    }

    private void SetPage(SchemaTable schema, string title)
    {
        ViewData["Title"] = title;
        ViewData["ActiveMenu"] = schema.Name;
        ViewData["Schema"] = schema;
    }

    private async Task FillListFiltersAsync(SchemaTable schema, CrudListViewModel model)
    {
        if (!schema.Name.Equals("enrollments", StringComparison.OrdinalIgnoreCase) &&
            !schema.Name.Equals("students", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        model.Campuses = await _crud.GetLookupAsync("campuses", model.CampusId?.ToString());
        model.Classes = await _crud.GetEnrollmentClassOptionsAsync();
    }

    internal static string DisplayLabel(SchemaColumn column)
    {
        if (column.FkTable is not null && column.Label.EndsWith(" ID", StringComparison.OrdinalIgnoreCase))
        {
            return column.Label[..^3];
        }

        return column.Label;
    }

    private static string? DefaultFormValue(SchemaColumn column) => column.ClrKind switch
    {
        "bool" => column.Name is "IsActive" or "is_active" or "is_enabled" or "is_core" ? "true" : "false",
        "date" => column.IsNullable ? null : DateTime.Today.ToString("yyyy-MM-dd"),
        "datetime" => column.IsNullable ? null : DateTime.Now.ToString("yyyy-MM-ddTHH:mm"),
        _ when column.Options.Length > 0 && column.IsNullable => null,
        _ when column.Options.Length > 0 => column.Options.Contains("active") ? "active" : column.Options.Contains("Active") ? "Active" : column.Options.Contains("Pending") ? "Pending" : column.Options.Contains("Enrolled") ? "Enrolled" : column.Options.Contains("Unpaid") ? "Unpaid" : column.Options[0],
        _ => null
    };

    private static string? FormValue(SchemaColumn column, object? value)
    {
        if (value is null) return null;
        return column.ClrKind switch
        {
            "date" when value is DateTime date => date.ToString("yyyy-MM-dd"),
            "datetime" when value is DateTime dateTime => dateTime.ToString("yyyy-MM-ddTHH:mm"),
            "time" when value is TimeSpan time => time.ToString(@"hh\:mm"),
            "bool" when value is bool flag => flag ? "true" : "false",
            _ => Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture)
        };
    }

    private static string FriendlySqlError(SchemaTable schema, SqlException ex) =>
        ex.Number is 2601 or 2627
            ? "A " + schema.Singular.ToLowerInvariant() + " with the same unique values already exists."
            : ex.Number == 547
                ? "The " + schema.Singular.ToLowerInvariant() + " could not be saved because a related value is missing or a rule was not met."
                : "The " + schema.Singular.ToLowerInvariant() + " record could not be saved. " + ex.Message;
}
