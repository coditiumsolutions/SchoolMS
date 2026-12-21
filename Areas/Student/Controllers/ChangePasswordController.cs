using Microsoft.AspNetCore.Mvc;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class ChangePasswordController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Change Password";
        ViewData["ActiveMenu"] = "ChangePassword";
        return View();
    }
}

