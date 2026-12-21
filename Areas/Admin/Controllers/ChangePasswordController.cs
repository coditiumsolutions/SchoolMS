using Microsoft.AspNetCore.Mvc;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class ChangePasswordController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Change Password";
        ViewData["ActiveMenu"] = "ChangePassword";
        return View();
    }
}

