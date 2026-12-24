using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolMS.Data;
using SchoolMS.Models;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class SchoolsController : Controller
{
    private readonly SchoolRepository _schools;

    public SchoolsController(SchoolRepository schools)
    {
        _schools = schools;
    }

    public async Task<IActionResult> Index(string? q, string? status)
    {
        ViewData["Title"] = "Schools";
        ViewData["ActiveMenu"] = "Schools";

        try
        {
            var model = new SchoolListViewModel
            {
                Query = q,
                Status = status,
                Schools = await _schools.GetAllAsync(q, status)
            };
            return View(model);
        }
        catch (Exception ex)
        {
            ViewData["Error"] = "Unable to load schools from the database. " + ex.Message;
            return View(new SchoolListViewModel { Query = q, Status = status });
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        ViewData["Title"] = "School Details";
        ViewData["ActiveMenu"] = "Schools";
        var school = await _schools.GetByIdAsync(id);
        return school is null ? NotFound() : View(school);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Add School";
        ViewData["ActiveMenu"] = "Schools";
        return View(new SchoolFormViewModel { IsActive = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SchoolFormViewModel model)
    {
        ViewData["Title"] = "Add School";
        ViewData["ActiveMenu"] = "Schools";
        await ValidateSchoolAsync(model);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var id = await _schools.CreateAsync(model);
            TempData["Success"] = "School created successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (SqlException ex)
        {
            ModelState.AddModelError(string.Empty, FriendlySqlError(ex));
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        ViewData["Title"] = "Edit School";
        ViewData["ActiveMenu"] = "Schools";
        var school = await _schools.GetByIdAsync(id);
        if (school is null) return NotFound();
        return View(ToForm(school));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SchoolFormViewModel model)
    {
        ViewData["Title"] = "Edit School";
        ViewData["ActiveMenu"] = "Schools";
        if (id != model.SchoolId) return BadRequest();

        await ValidateSchoolAsync(model);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _schools.UpdateAsync(model);
            TempData["Success"] = "School updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (SqlException ex)
        {
            ModelState.AddModelError(string.Empty, FriendlySqlError(ex));
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        ViewData["Title"] = "Delete School";
        ViewData["ActiveMenu"] = "Schools";
        var school = await _schools.GetByIdAsync(id);
        if (school is null) return NotFound();
        ViewData["HasRelated"] = await _schools.HasRelatedRecordsAsync(id);
        return View(school);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var school = await _schools.GetByIdAsync(id);
        if (school is null) return NotFound();

        if (await _schools.HasRelatedRecordsAsync(id))
        {
            TempData["Error"] = "This school cannot be deleted because related records exist. Mark the school inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        try
        {
            await _schools.DeleteAsync(id);
            TempData["Success"] = "School deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (SqlException)
        {
            TempData["Error"] = "This school cannot be deleted because related records exist. Mark the school inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    private async Task ValidateSchoolAsync(SchoolFormViewModel model)
    {
        if (!string.IsNullOrWhiteSpace(model.SchoolCode) &&
            await _schools.CodeExistsAsync(model.SchoolCode, model.SchoolId > 0 ? model.SchoolId : null))
        {
            ModelState.AddModelError(nameof(model.SchoolCode), "This school code already exists.");
        }
    }

    private static SchoolFormViewModel ToForm(School school) => new()
    {
        SchoolId = school.SchoolId,
        SchoolName = school.SchoolName,
        SchoolCode = school.SchoolCode,
        Address = school.Address,
        Phone = school.Phone,
        Email = school.Email,
        Website = school.Website,
        IsActive = school.IsActive
    };

    private static string FriendlySqlError(SqlException ex) =>
        ex.Number is 2601 or 2627
            ? "This school code already exists."
            : "The school record could not be saved. " + ex.Message;
}
