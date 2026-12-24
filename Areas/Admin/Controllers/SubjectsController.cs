using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolMS.Data;
using SchoolMS.Models;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class SubjectsController : Controller
{
    private readonly SubjectRepository _subjects;

    public SubjectsController(SubjectRepository subjects)
    {
        _subjects = subjects;
    }

    public async Task<IActionResult> Index(string? q, int? schoolId, string? status)
    {
        ViewData["Title"] = "Subjects";
        ViewData["ActiveMenu"] = "Subjects";

        try
        {
            var model = new SubjectListViewModel
            {
                Query = q,
                SchoolId = schoolId,
                Status = status,
                Subjects = await _subjects.GetAllAsync(q, schoolId, status),
                Schools = await _subjects.GetSchoolOptionsAsync(schoolId)
            };
            return View(model);
        }
        catch (Exception ex)
        {
            ViewData["Error"] = "Unable to load subjects from the database. " + ex.Message;
            return View(new SubjectListViewModel { Query = q, SchoolId = schoolId, Status = status });
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        ViewData["Title"] = "Subject Details";
        ViewData["ActiveMenu"] = "Subjects";
        var subject = await _subjects.GetByIdAsync(id);
        return subject is null ? NotFound() : View(subject);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewData["Title"] = "Add Subject";
        ViewData["ActiveMenu"] = "Subjects";
        return View(await BuildFormAsync(new SubjectFormViewModel { IsActive = true }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SubjectFormViewModel model)
    {
        ViewData["Title"] = "Add Subject";
        ViewData["ActiveMenu"] = "Subjects";
        await ValidateSubjectAsync(model);
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            var id = await _subjects.CreateAsync(model);
            TempData["Success"] = "Subject created successfully.";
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
        ViewData["Title"] = "Edit Subject";
        ViewData["ActiveMenu"] = "Subjects";
        var subject = await _subjects.GetByIdAsync(id);
        if (subject is null) return NotFound();
        return View(await BuildFormAsync(ToForm(subject)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SubjectFormViewModel model)
    {
        ViewData["Title"] = "Edit Subject";
        ViewData["ActiveMenu"] = "Subjects";
        if (id != model.SubjectId) return BadRequest();

        await ValidateSubjectAsync(model);
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            await _subjects.UpdateAsync(model);
            TempData["Success"] = "Subject updated successfully.";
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
        ViewData["Title"] = "Delete Subject";
        ViewData["ActiveMenu"] = "Subjects";
        var subject = await _subjects.GetByIdAsync(id);
        if (subject is null) return NotFound();
        ViewData["HasRelated"] = await _subjects.HasRelatedRecordsAsync(id);
        return View(subject);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var subject = await _subjects.GetByIdAsync(id);
        if (subject is null) return NotFound();

        if (await _subjects.HasRelatedRecordsAsync(id))
        {
            TempData["Error"] = "This subject cannot be deleted because related records exist. Mark the subject inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        try
        {
            await _subjects.DeleteAsync(id);
            TempData["Success"] = "Subject deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (SqlException)
        {
            TempData["Error"] = "This subject cannot be deleted because related records exist. Mark the subject inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    private async Task ValidateSubjectAsync(SubjectFormViewModel model)
    {
        if (model.SchoolId > 0 && !await _subjects.SchoolExistsAsync(model.SchoolId))
        {
            ModelState.AddModelError(nameof(model.SchoolId), "Selected school was not found.");
        }

        if (model.SchoolId > 0 && !string.IsNullOrWhiteSpace(model.SubjectName) &&
            await _subjects.NameExistsAsync(model.SchoolId, model.SubjectName, model.SubjectId > 0 ? model.SubjectId : null))
        {
            ModelState.AddModelError(nameof(model.SubjectName), "This subject name already exists for the selected school.");
        }

        if (model.SchoolId > 0 && !string.IsNullOrWhiteSpace(model.SubjectCode) &&
            await _subjects.CodeExistsAsync(model.SchoolId, model.SubjectCode, model.SubjectId > 0 ? model.SubjectId : null))
        {
            ModelState.AddModelError(nameof(model.SubjectCode), "This subject code already exists for the selected school.");
        }
    }

    private async Task<SubjectFormViewModel> BuildFormAsync(SubjectFormViewModel model)
    {
        model.Schools = await _subjects.GetSchoolOptionsAsync(model.SchoolId);
        return model;
    }

    private static SubjectFormViewModel ToForm(Subject subject) => new()
    {
        SubjectId = subject.SubjectId,
        SchoolId = subject.SchoolId,
        SubjectName = subject.SubjectName,
        SubjectCode = subject.SubjectCode,
        Description = subject.Description,
        IsActive = subject.IsActive
    };

    private static string FriendlySqlError(SqlException ex) =>
        ex.Number is 2601 or 2627
            ? "This subject already exists for the selected school."
            : "The subject record could not be saved. " + ex.Message;
}
