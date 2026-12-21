using Microsoft.AspNetCore.Mvc;

namespace SchoolMS.Areas.Teacher.Controllers;

[Area("Teacher")]
public class ChangePasswordController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Change Password";
        ViewData["ActiveMenu"] = "ChangePassword";
        return View();
    }
}

