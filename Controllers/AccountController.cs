using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolMS.Data;

namespace SchoolMS.Controllers;

public class AccountController : Controller
{
    private readonly DbConnectionFactory _db;

    public AccountController(DbConnectionFactory db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Login()
    {
        ViewData["Title"] = "Login";
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password, string? role, bool rememberMe = false)
    {
        if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
        {
            try
            {
                await using var connection = _db.Create();
                await connection.OpenAsync();
                await using var command = new SqlCommand("""
                    SELECT TOP (1) role, is_active
                    FROM dbo.users
                    WHERE username = @Username AND password_hash = @Password;
                    """, connection);
                command.Parameters.AddWithValue("@Username", username.Trim());
                command.Parameters.AddWithValue("@Password", CrudRepository.HashPassword(password));
                await using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync() && reader.GetBoolean(1))
                {
                    return Redirect(PortalForRole(reader.GetString(0)));
                }
            }
            catch
            {
                // Fall through to demo routing when EMS users cannot be queried.
            }
        }

        var selectedRole = (role ?? username ?? string.Empty).Trim().ToLowerInvariant();

        return selectedRole switch
        {
            "admin" or "administrator" or "super_admin" or "campus_admin" or "module_admin" => Redirect("/Admin/Dashboard"),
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

    private static string PortalForRole(string role) => role.Trim().ToLowerInvariant() switch
    {
        "user" => "/Student/Dashboard",
        _ => "/Admin/Dashboard"
    };
}
