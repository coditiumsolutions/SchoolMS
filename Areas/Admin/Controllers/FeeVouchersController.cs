using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Admin.Controllers;

[Area("Admin")]
public class FeeVouchersController : Controller
{
    public IActionResult Index()
    {
        var page = AdminModuleCatalog.Get("FeeVouchers");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "FeeVouchers";
        return View(page);
    }
}
