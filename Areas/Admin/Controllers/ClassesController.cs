using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolMS.Data;
using SchoolMS.Models;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class ClassesController : Controller
{
    private readonly ClassRepository _classes;

    public ClassesController(ClassRepository classes)
    {
        _classes = classes;
    }

    public async Task<IActionResult> Index(string? q, int? schoolId, int? branchId, string? status)
    {
        ViewData["Title"] = "Classes";
        ViewData["ActiveMenu"] = "Classes";

        try
        {
            var model = new ClassListViewModel
            {
                Query = q,
                SchoolId = schoolId,
                BranchId = branchId,
                Status = status,
                Classes = await _classes.GetAllAsync(q, schoolId, branchId, status),
                Schools = await _classes.GetSchoolOptionsAsync(schoolId),
                Branches = await _classes.GetBranchOptionsAsync(branchId, schoolId)
            };
            return View(model);
        }
        catch (Exception ex)
        {
            ViewData["Error"] = "Unable to load classes from the database. " + ex.Message;
            return View(new ClassListViewModel { Query = q, SchoolId = schoolId, BranchId = branchId, Status = status });
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        ViewData["Title"] = "Class Details";
        ViewData["ActiveMenu"] = "Classes";
        var schoolClass = await _classes.GetByIdAsync(id);
        return schoolClass is null ? NotFound() : View(schoolClass);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewData["Title"] = "Add Class";
        ViewData["ActiveMenu"] = "Classes";
        return View(await BuildFormAsync(new ClassFormViewModel { IsActive = true }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClassFormViewModel model)
    {
        ViewData["Title"] = "Add Class";
        ViewData["ActiveMenu"] = "Classes";
        await ValidateClassAsync(model);
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            var id = await _classes.CreateAsync(model);
            TempData["Success"] = "Class created successfully.";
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
        ViewData["Title"] = "Edit Class";
        ViewData["ActiveMenu"] = "Classes";
        var schoolClass = await _classes.GetByIdAsync(id);
        if (schoolClass is null) return NotFound();
        return View(await BuildFormAsync(ToForm(schoolClass)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ClassFormViewModel model)
    {
        ViewData["Title"] = "Edit Class";
        ViewData["ActiveMenu"] = "Classes";
        if (id != model.ClassId) return BadRequest();

        await ValidateClassAsync(model);
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            await _classes.UpdateAsync(model);
            TempData["Success"] = "Class updated successfully.";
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
        ViewData["Title"] = "Delete Class";
        ViewData["ActiveMenu"] = "Classes";
        var schoolClass = await _classes.GetByIdAsync(id);
        if (schoolClass is null) return NotFound();
        ViewData["HasRelated"] = await _classes.HasRelatedRecordsAsync(id);
        return View(schoolClass);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var schoolClass = await _classes.GetByIdAsync(id);
        if (schoolClass is null) return NotFound();

        if (await _classes.HasRelatedRecordsAsync(id))
        {
            TempData["Error"] = "This class cannot be deleted because related records exist. Mark the class inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        try
        {
            await _classes.DeleteAsync(id);
            TempData["Success"] = "Class deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (SqlException)
        {
            TempData["Error"] = "This class cannot be deleted because related records exist. Mark the class inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    private async Task ValidateClassAsync(ClassFormViewModel model)
    {
        if (model.BranchId > 0 && !await _classes.BranchExistsAsync(model.BranchId))
        {
            ModelState.AddModelError(nameof(model.BranchId), "Selected branch was not found.");
        }

        if (model.BranchId > 0 && !string.IsNullOrWhiteSpace(model.ClassName) &&
            await _classes.NameExistsAsync(model.BranchId, model.ClassName, model.ClassId > 0 ? model.ClassId : null))
        {
            ModelState.AddModelError(nameof(model.ClassName), "This class name already exists for the selected branch.");
        }

        if (model.BranchId > 0 && !string.IsNullOrWhiteSpace(model.ClassCode) &&
            await _classes.CodeExistsAsync(model.BranchId, model.ClassCode, model.ClassId > 0 ? model.ClassId : null))
        {
            ModelState.AddModelError(nameof(model.ClassCode), "This class code already exists for the selected branch.");
        }
    }

    private async Task<ClassFormViewModel> BuildFormAsync(ClassFormViewModel model)
    {
        model.Branches = await _classes.GetBranchOptionsAsync(model.BranchId);
        return model;
    }

    private static ClassFormViewModel ToForm(SchoolClass schoolClass) => new()
    {
        ClassId = schoolClass.ClassId,
        BranchId = schoolClass.BranchId,
        ClassName = schoolClass.ClassName,
        ClassCode = schoolClass.ClassCode,
        DisplayOrder = schoolClass.DisplayOrder,
        IsActive = schoolClass.IsActive
    };

    private static string FriendlySqlError(SqlException ex) =>
        ex.Number is 2601 or 2627
            ? "This class already exists for the selected branch."
            : "The class record could not be saved. " + ex.Message;
}
