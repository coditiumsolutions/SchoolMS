using Microsoft.AspNetCore.Mvc;
using SchoolMS.Data;

namespace SchoolMS.Areas.Student.Controllers;

[Area("Student")]
public class PaymentHistoryController : Controller
{
    private readonly DbConnectionFactory _db;
    public PaymentHistoryController(DbConnectionFactory db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var page = await StudentModuleCatalog.GetAsync(_db, "PaymentHistory");
        if (page is null) return NotFound();
        ViewData["Title"] = page.Title;
        ViewData["ActiveMenu"] = "PaymentHistory";
        return View(page);
    }
}
