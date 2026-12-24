using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolMS.Data;
using SchoolMS.Models;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class BranchesController : Controller
{
    private readonly BranchRepository _branches;

    public BranchesController(BranchRepository branches)
    {
        _branches = branches;
    }

    public async Task<IActionResult> Index(string? q, int? schoolId, string? status)
    {
        ViewData["Title"] = "Branches";
        ViewData["ActiveMenu"] = "Branches";

        try
        {
            var model = new BranchListViewModel
            {
                Query = q,
                SchoolId = schoolId,
                Status = status,
                Branches = await _branches.GetAllAsync(q, schoolId, status),
                Schools = await _branches.GetSchoolOptionsAsync(schoolId)
            };
            return View(model);
        }
        catch (Exception ex)
        {
            ViewData["Error"] = "Unable to load branches from the database. " + ex.Message;
            return View(new BranchListViewModel { Query = q, SchoolId = schoolId, Status = status });
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        ViewData["Title"] = "Branch Details";
        ViewData["ActiveMenu"] = "Branches";
        var branch = await _branches.GetByIdAsync(id);
        return branch is null ? NotFound() : View(branch);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewData["Title"] = "Add Branch";
        ViewData["ActiveMenu"] = "Branches";
        return View(await BuildFormAsync(new BranchFormViewModel { IsActive = true }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BranchFormViewModel model)
    {
        ViewData["Title"] = "Add Branch";
        ViewData["ActiveMenu"] = "Branches";
        await ValidateBranchAsync(model);
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            var id = await _branches.CreateAsync(model);
            TempData["Success"] = "Branch created successfully.";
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
        ViewData["Title"] = "Edit Branch";
        ViewData["ActiveMenu"] = "Branches";
        var branch = await _branches.GetByIdAsync(id);
        if (branch is null) return NotFound();
        return View(await BuildFormAsync(ToForm(branch)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BranchFormViewModel model)
    {
        ViewData["Title"] = "Edit Branch";
        ViewData["ActiveMenu"] = "Branches";
        if (id != model.BranchId) return BadRequest();

        await ValidateBranchAsync(model);
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            await _branches.UpdateAsync(model);
            TempData["Success"] = "Branch updated successfully.";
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
        ViewData["Title"] = "Delete Branch";
        ViewData["ActiveMenu"] = "Branches";
        var branch = await _branches.GetByIdAsync(id);
        if (branch is null) return NotFound();
        ViewData["HasRelated"] = await _branches.HasRelatedRecordsAsync(id);
        return View(branch);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var branch = await _branches.GetByIdAsync(id);
        if (branch is null) return NotFound();

        if (await _branches.HasRelatedRecordsAsync(id))
        {
            TempData["Error"] = "This branch cannot be deleted because related records exist. Mark the branch inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        try
        {
            await _branches.DeleteAsync(id);
            TempData["Success"] = "Branch deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (SqlException)
        {
            TempData["Error"] = "This branch cannot be deleted because related records exist. Mark the branch inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    private async Task ValidateBranchAsync(BranchFormViewModel model)
    {
        if (model.SchoolId > 0 && !await _branches.SchoolExistsAsync(model.SchoolId))
        {
            ModelState.AddModelError(nameof(model.SchoolId), "Selected school was not found.");
        }

        if (model.SchoolId > 0 && !string.IsNullOrWhiteSpace(model.BranchCode) &&
            await _branches.CodeExistsAsync(model.SchoolId, model.BranchCode, model.BranchId > 0 ? model.BranchId : null))
        {
            ModelState.AddModelError(nameof(model.BranchCode), "This branch code already exists for the selected school.");
        }
    }

    private async Task<BranchFormViewModel> BuildFormAsync(BranchFormViewModel model)
    {
        model.Schools = await _branches.GetSchoolOptionsAsync(model.SchoolId);
        return model;
    }

    private static BranchFormViewModel ToForm(Branch branch) => new()
    {
        BranchId = branch.BranchId,
        SchoolId = branch.SchoolId,
        BranchName = branch.BranchName,
        BranchCode = branch.BranchCode,
        Address = branch.Address,
        Phone = branch.Phone,
        IsActive = branch.IsActive
    };

    private static string FriendlySqlError(SqlException ex) =>
        ex.Number is 2601 or 2627
            ? "This branch code already exists for the selected school."
            : "The branch record could not be saved. " + ex.Message;
}
