using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class PaymentHistoryController : Controller
{
    public IActionResult Index()
    {
        var page = StudentModuleCatalog.Get("PaymentHistory");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "PaymentHistory";
        return View(page);
    }
}
