using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class FeePaymentsController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("FeePayments");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "FeePayments";
        return View(page);
    }
}
