using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolMS.Data;
using SchoolMS.Models;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class SectionsController : Controller
{
    private readonly SectionRepository _sections;

    public SectionsController(SectionRepository sections)
    {
        _sections = sections;
    }

    public async Task<IActionResult> Index(string? q, int? schoolId, int? classId, string? status)
    {
        ViewData["Title"] = "Sections";
        ViewData["ActiveMenu"] = "Sections";

        try
        {
            var model = new SectionListViewModel
            {
                Query = q,
                SchoolId = schoolId,
                ClassId = classId,
                Status = status,
                Sections = await _sections.GetAllAsync(q, schoolId, classId, status),
                Schools = await _sections.GetSchoolOptionsAsync(schoolId),
                Classes = await _sections.GetClassOptionsAsync(classId, schoolId)
            };
            return View(model);
        }
        catch (Exception ex)
        {
            ViewData["Error"] = "Unable to load sections from the database. " + ex.Message;
            return View(new SectionListViewModel { Query = q, SchoolId = schoolId, ClassId = classId, Status = status });
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        ViewData["Title"] = "Section Details";
        ViewData["ActiveMenu"] = "Sections";
        var classSection = await _sections.GetByIdAsync(id);
        return classSection is null ? NotFound() : View(classSection);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewData["Title"] = "Add Section";
        ViewData["ActiveMenu"] = "Sections";
        return View(await BuildFormAsync(new SectionFormViewModel { Capacity = 30, IsActive = true }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SectionFormViewModel model)
    {
        ViewData["Title"] = "Add Section";
        ViewData["ActiveMenu"] = "Sections";
        await ValidateSectionAsync(model);
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            var id = await _sections.CreateAsync(model);
            TempData["Success"] = "Section created successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (SqlException ex)
        {
            ModelState.AddModelError(string.Empty, FriendlySqlError(ex));
            return View(await BuildFormAsync(model));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        ViewData["Title"] = "Edit Section";
        ViewData["ActiveMenu"] = "Sections";
        var classSection = await _sections.GetByIdAsync(id);
        if (classSection is null) return NotFound();
        return View(await BuildFormAsync(ToForm(classSection)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SectionFormViewModel model)
    {
        ViewData["Title"] = "Edit Section";
        ViewData["ActiveMenu"] = "Sections";
        if (id != model.SectionId) return BadRequest();

        await ValidateSectionAsync(model);
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            await _sections.UpdateAsync(model);
            TempData["Success"] = "Section updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (SqlException ex)
        {
            ModelState.AddModelError(string.Empty, FriendlySqlError(ex));
            return View(await BuildFormAsync(model));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        ViewData["Title"] = "Delete Section";
        ViewData["ActiveMenu"] = "Sections";
        var classSection = await _sections.GetByIdAsync(id);
        if (classSection is null) return NotFound();
        ViewData["HasRelated"] = await _sections.HasRelatedRecordsAsync(id);
        return View(classSection);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var classSection = await _sections.GetByIdAsync(id);
        if (classSection is null) return NotFound();

        if (await _sections.HasRelatedRecordsAsync(id))
        {
            TempData["Error"] = "This section cannot be deleted because related records exist. Mark the section inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        try
        {
            await _sections.DeleteAsync(id);
            TempData["Success"] = "Section deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (SqlException)
        {
            TempData["Error"] = "This section cannot be deleted because related records exist. Mark the section inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    private async Task ValidateSectionAsync(SectionFormViewModel model)
    {
        if (model.ClassId > 0 && !await _sections.ClassExistsAsync(model.ClassId))
        {
            ModelState.AddModelError(nameof(model.ClassId), "Selected class was not found.");
        }

        if (model.ClassId > 0 && !string.IsNullOrWhiteSpace(model.SectionName) &&
            await _sections.NameExistsAsync(model.ClassId, model.SectionName, model.SectionId > 0 ? model.SectionId : null))
        {
            ModelState.AddModelError(nameof(model.SectionName), "This section name already exists for the selected class.");
        }
    }

    private async Task<SectionFormViewModel> BuildFormAsync(SectionFormViewModel model)
    {
        model.Classes = await _sections.GetClassOptionsAsync(model.ClassId);
        return model;
    }

    private static SectionFormViewModel ToForm(ClassSection classSection) => new()
    {
        SectionId = classSection.SectionId,
        ClassId = classSection.ClassId,
        SectionName = classSection.SectionName,
        Capacity = classSection.Capacity,
        IsActive = classSection.IsActive
    };

    private static string FriendlySqlError(SqlException ex) =>
        ex.Number is 2601 or 2627
            ? "This section name already exists for the selected class."
            : "The section record could not be saved. " + ex.Message;
}
