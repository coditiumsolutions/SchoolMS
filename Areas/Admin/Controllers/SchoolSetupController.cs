using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;
using SchoolMS.Models;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class SchoolSetupController : Controller
{
    private readonly SchoolSetupStore _store;

    public SchoolSetupController(SchoolSetupStore store)
    {
        _store = store;
    }

    public IActionResult Index()
    {
        ViewData["Title"] = "School Setup";
        ViewData["ActiveMenu"] = "SchoolSetup";
        return View(BuildModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Save(string headerTitle)
    {
        _store.SaveTitle(headerTitle);
        TempData["SetupMessage"] = "Top navbar title saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddImage(IFormFile? sidebarImage)
    {
        try
        {
            if (sidebarImage is null)
            {
                throw new InvalidOperationException("Choose an image file to add.");
            }

            _store.SaveSidebarImage(sidebarImage);
            TempData["SetupMessage"] = "Side navbar image added to the schoolsetup folder.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["SetupError"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private SchoolSetupViewModel BuildModel()
    {
        var settings = _store.Get();
        return new SchoolSetupViewModel
        {
            HeaderTitle = settings.HeaderTitle,
            SidebarImageUrl = _store.GetSidebarImageUrl()
        };
    }
}
