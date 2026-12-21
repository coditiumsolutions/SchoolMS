using Microsoft.AspNetCore.Mvc;
using SchoolMS.Models;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class ProfileController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "My Profile";
        ViewData["ActiveMenu"] = "Profile";
        return View(new ProfileViewModel
        {
            Role = "Student",
            FullName = "Ahmed Raza",
            Username = "ahmed.raza",
            Email = "ahmed.raza@crescent.edu.pk",
            Phone = "0311-4445566",
            DepartmentOrClass = "Grade 8-A",
            Identifier = "STU-0801",
            Address = "Gulberg, Lahore"
        });
    }
}

