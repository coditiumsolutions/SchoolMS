using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class LibraryBooksController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("LibraryBooks");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "LibraryBooks";
        return View(page);
    }
}
