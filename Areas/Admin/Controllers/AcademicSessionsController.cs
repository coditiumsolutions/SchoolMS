using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolMS.Data;
using SchoolMS.Models;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class AcademicSessionsController : Controller
{
    private readonly AcademicSessionRepository _sessions;

    public AcademicSessionsController(AcademicSessionRepository sessions)
    {
        _sessions = sessions;
    }

    public async Task<IActionResult> Index(string? q, int? schoolId, string? status)
    {
        ViewData["Title"] = "Academic Sessions";
        ViewData["ActiveMenu"] = "AcademicSessions";

        try
        {
            var model = new AcademicSessionListViewModel
            {
                Query = q,
                SchoolId = schoolId,
                Status = status,
                Sessions = await _sessions.GetAllAsync(q, schoolId, status),
                Schools = await _sessions.GetSchoolOptionsAsync(schoolId)
            };
            return View(model);
        }
        catch (Exception ex)
        {
            ViewData["Error"] = "Unable to load academic sessions from the database. " + ex.Message;
            return View(new AcademicSessionListViewModel { Query = q, SchoolId = schoolId, Status = status });
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        ViewData["Title"] = "Academic Session Details";
        ViewData["ActiveMenu"] = "AcademicSessions";
        var session = await _sessions.GetByIdAsync(id);
        return session is null ? NotFound() : View(session);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewData["Title"] = "Add Academic Session";
        ViewData["ActiveMenu"] = "AcademicSessions";
        return View(await BuildFormAsync(new AcademicSessionFormViewModel
        {
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddYears(1).AddDays(-1),
            IsActive = true
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AcademicSessionFormViewModel model)
    {
        ViewData["Title"] = "Add Academic Session";
        ViewData["ActiveMenu"] = "AcademicSessions";
        await ValidateSessionAsync(model);
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            var id = await _sessions.CreateAsync(model);
            TempData["Success"] = "Academic session created successfully.";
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
        ViewData["Title"] = "Edit Academic Session";
        ViewData["ActiveMenu"] = "AcademicSessions";
        var session = await _sessions.GetByIdAsync(id);
        if (session is null) return NotFound();
        return View(await BuildFormAsync(ToForm(session)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AcademicSessionFormViewModel model)
    {
        ViewData["Title"] = "Edit Academic Session";
        ViewData["ActiveMenu"] = "AcademicSessions";
        if (id != model.AcademicSessionId) return BadRequest();

        await ValidateSessionAsync(model);
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            await _sessions.UpdateAsync(model);
            TempData["Success"] = "Academic session updated successfully.";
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
        ViewData["Title"] = "Delete Academic Session";
        ViewData["ActiveMenu"] = "AcademicSessions";
        var session = await _sessions.GetByIdAsync(id);
        if (session is null) return NotFound();
        ViewData["HasRelated"] = await _sessions.HasRelatedRecordsAsync(id);
        return View(session);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var session = await _sessions.GetByIdAsync(id);
        if (session is null) return NotFound();

        if (await _sessions.HasRelatedRecordsAsync(id))
        {
            TempData["Error"] = "This academic session cannot be deleted because related records exist. Mark the session inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        try
        {
            await _sessions.DeleteAsync(id);
            TempData["Success"] = "Academic session deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (SqlException)
        {
            TempData["Error"] = "This academic session cannot be deleted because related records exist. Mark the session inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    private async Task ValidateSessionAsync(AcademicSessionFormViewModel model)
    {
        if (model.SchoolId > 0 && !await _sessions.SchoolExistsAsync(model.SchoolId))
        {
            ModelState.AddModelError(nameof(model.SchoolId), "Selected school was not found.");
        }

        if (model.StartDate.HasValue && model.EndDate.HasValue && model.EndDate.Value.Date < model.StartDate.Value.Date)
        {
            ModelState.AddModelError(nameof(model.EndDate), "End date cannot be earlier than start date.");
        }

        if (model.SchoolId > 0 && !string.IsNullOrWhiteSpace(model.SessionName) &&
            await _sessions.NameExistsAsync(model.SchoolId, model.SessionName, model.AcademicSessionId > 0 ? model.AcademicSessionId : null))
        {
            ModelState.AddModelError(nameof(model.SessionName), "This session name already exists for the selected school.");
        }
    }

    private async Task<AcademicSessionFormViewModel> BuildFormAsync(AcademicSessionFormViewModel model)
    {
        model.Schools = await _sessions.GetSchoolOptionsAsync(model.SchoolId);
        return model;
    }

    private static AcademicSessionFormViewModel ToForm(AcademicSession session) => new()
    {
        AcademicSessionId = session.AcademicSessionId,
        SchoolId = session.SchoolId,
        SessionName = session.SessionName,
        StartDate = session.StartDate,
        EndDate = session.EndDate,
        IsCurrent = session.IsCurrent,
        IsActive = session.IsActive
    };

    private static string FriendlySqlError(SqlException ex) =>
        ex.Number is 2601 or 2627
            ? "This session name already exists for the selected school."
            : "The academic session could not be saved. " + ex.Message;
}
