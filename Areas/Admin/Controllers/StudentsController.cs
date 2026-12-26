using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolMS.Data;
using SchoolMS.Models;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class StudentsController : Controller
{
    private readonly StudentRepository _students;

    public StudentsController(StudentRepository students)
    {
        _students = students;
    }

    public async Task<IActionResult> Index(string? q, int? schoolId, int? branchId, int? classId, string? status)
    {
        ViewData["Title"] = "Students";
        ViewData["ActiveMenu"] = "Students";

        try
        {
            await _students.EnsureLookupsAsync();
            var model = new StudentListViewModel
            {
                Query = q,
                SchoolId = schoolId,
                BranchId = branchId,
                ClassId = classId,
                Status = status,
                Students = await _students.GetAllAsync(q, schoolId, branchId, classId, status),
                Schools = await _students.GetSchoolOptionsAsync(schoolId),
                Branches = await _students.GetBranchOptionsAsync(branchId, schoolId),
                Classes = await _students.GetClassFilterOptionsAsync(classId, schoolId, branchId)
            };
            return View(model);
        }
        catch (Exception ex)
        {
            ViewData["Error"] = "Unable to load students from the database. " + ex.Message;
            return View(new StudentListViewModel { Query = q, SchoolId = schoolId, BranchId = branchId, ClassId = classId, Status = status });
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        ViewData["Title"] = "Student Details";
        ViewData["ActiveMenu"] = "Students";
        var student = await _students.GetByIdAsync(id);
        return student is null ? NotFound() : View(student);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewData["Title"] = "Add Student";
        ViewData["ActiveMenu"] = "Students";
        await _students.EnsureLookupsAsync();
        return View(await BuildFormAsync(new StudentFormViewModel
        {
            AdmissionDate = DateTime.Today,
            IsActive = true
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentFormViewModel model)
    {
        ViewData["Title"] = "Add Student";
        ViewData["ActiveMenu"] = "Students";
        await ValidateStudentAsync(model);
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            var id = await _students.CreateAsync(model);
            TempData["Success"] = "Student created successfully.";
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
        ViewData["Title"] = "Edit Student";
        ViewData["ActiveMenu"] = "Students";
        var student = await _students.GetByIdAsync(id);
        if (student is null) return NotFound();
        return View(await BuildFormAsync(ToForm(student)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentFormViewModel model)
    {
        ViewData["Title"] = "Edit Student";
        ViewData["ActiveMenu"] = "Students";
        if (id != model.StudentId) return BadRequest();

        await ValidateStudentAsync(model);
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            await _students.UpdateAsync(model);
            TempData["Success"] = "Student updated successfully.";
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
        ViewData["Title"] = "Delete Student";
        ViewData["ActiveMenu"] = "Students";
        var student = await _students.GetByIdAsync(id);
        if (student is null) return NotFound();
        ViewData["HasRelated"] = await _students.HasRelatedRecordsAsync(id);
        return View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _students.GetByIdAsync(id);
        if (student is null) return NotFound();

        if (await _students.HasRelatedRecordsAsync(id))
        {
            TempData["Error"] = "This student cannot be deleted because related records exist. Mark the student inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        try
        {
            await _students.DeleteAsync(id);
            TempData["Success"] = "Student deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (SqlException)
        {
            TempData["Error"] = "This student cannot be deleted because related records exist. Mark the student inactive instead.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    private async Task ValidateStudentAsync(StudentFormViewModel model)
    {
        if (model.DateOfBirth.HasValue && model.DateOfBirth.Value.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(model.DateOfBirth), "Date of birth cannot be in the future.");
        }

        if (model.BranchId > 0 && !await _students.BranchExistsAsync(model.BranchId))
        {
            ModelState.AddModelError(nameof(model.BranchId), "Selected branch was not found.");
        }

        if (model.ClassId is > 0 && model.BranchId > 0 &&
            !await _students.ClassBelongsToBranchAsync(model.ClassId.Value, model.BranchId))
        {
            ModelState.AddModelError(nameof(model.ClassId), "Selected class does not belong to the selected branch.");
        }

        if (model.SectionId is > 0)
        {
            if (model.ClassId is not > 0)
            {
                ModelState.AddModelError(nameof(model.SectionId), "Select a class before choosing a section.");
            }
            else if (!await _students.SectionBelongsToClassAsync(model.SectionId.Value, model.ClassId.Value))
            {
                ModelState.AddModelError(nameof(model.SectionId), "Selected section does not belong to the selected class.");
            }
        }

        if (model.BranchId > 0 && !string.IsNullOrWhiteSpace(model.StudentCode) &&
            await _students.CodeExistsAsync(model.BranchId, model.StudentCode, model.StudentId > 0 ? model.StudentId : null))
        {
            ModelState.AddModelError(nameof(model.StudentCode), "This student code already exists for the selected branch.");
        }
    }

    private async Task<StudentFormViewModel> BuildFormAsync(StudentFormViewModel model)
    {
        model.Branches = await _students.GetBranchOptionsAsync(model.BranchId);
        model.Classes = await _students.GetClassesAsync(model.ClassId);
        model.Sections = await _students.GetSectionsAsync(model.SectionId);
        return model;
    }

    private static StudentFormViewModel ToForm(SchoolMS.Models.Student student) => new()
    {
        StudentId = student.StudentId,
        BranchId = student.BranchId,
        ClassId = student.ClassId,
        SectionId = student.SectionId,
        StudentCode = student.StudentCode,
        FullName = student.FullName,
        Gender = student.Gender,
        DateOfBirth = student.DateOfBirth,
        BloodGroup = student.BloodGroup,
        AdmissionDate = student.AdmissionDate,
        Phone = student.Phone,
        Email = student.Email,
        Address = student.Address,
        PhotoPath = student.PhotoPath,
        IsActive = student.IsActive
    };

    private static string FriendlySqlError(SqlException ex) =>
        ex.Number is 2601 or 2627
            ? "This student code already exists for the selected branch."
            : "The student record could not be saved. " + ex.Message;
}
