using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class FeeVouchersController : Controller
{
    public IActionResult Index()
    {
        var page = StudentModuleCatalog.Get("FeeVouchers");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "FeeVouchers";
        return View(page);
    }
}
