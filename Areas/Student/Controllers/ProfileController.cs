using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class ProfileController : Controller
{
    private readonly DbConnectionFactory _db;
    public ProfileController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "My Profile";
        ViewData["ActiveMenu"] = "Profile";
        return View(await EmsPortalData.ProfileAsync(_db, "Student"));
    }
}
