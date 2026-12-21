using Microsoft.AspNetCore.Mvc;

namespace SchoolMS.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        ViewData["Title"] = "Login";
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(string username, string password, string? role, bool rememberMe = false)
    {
        var selectedRole = (role ?? username ?? string.Empty).Trim().ToLowerInvariant();

        return selectedRole switch
        {
            "admin" or "administrator" => Redirect("/Admin/Dashboard"),
            "teacher" or "ayesha.khan" => Redirect("/Teacher/Dashboard"),
            "student" or "ahmed.raza" => Redirect("/Student/Dashboard"),
            _ => Redirect("/Admin/Dashboard")
        };
    }

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        ViewData["Title"] = "Forgot Password";
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ForgotPassword(string email)
    {
        TempData["ResetMessage"] = "If this email is registered, a reset link will be sent. Demo mode does not send email.";
        return RedirectToAction(nameof(ForgotPassword));
    }

    public IActionResult Logout()
    {
        return RedirectToAction(nameof(Login));
    }
}
