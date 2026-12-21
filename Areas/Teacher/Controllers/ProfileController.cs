using Microsoft.AspNetCore.Mvc;
using SchoolMS.Models;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class ProfileController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "My Profile";
        ViewData["ActiveMenu"] = "Profile";
        return View(new ProfileViewModel
        {
            Role = "Teacher",
            FullName = "Ayesha Khan",
            Username = "ayesha.khan",
            Email = "ayesha.khan@crescent.edu.pk",
            Phone = "0301-2223344",
            DepartmentOrClass = "English Department",
            Identifier = "EMP-001",
            Address = "Johar Town, Lahore"
        });
    }
}

