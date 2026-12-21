using Microsoft.AspNetCore.Mvc;
using SchoolMS.Models;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class ProfileController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "My Profile";
        ViewData["ActiveMenu"] = "Profile";
        return View(new ProfileViewModel
        {
            Role = "Administrator",
            FullName = "System Administrator",
            Username = "admin",
            Email = "admin@crescent.edu.pk",
            Phone = "0300-1112233",
            DepartmentOrClass = "Administration",
            Identifier = "EMP-000",
            Address = "Main Campus, Gulberg III, Lahore"
        });
    }
}

