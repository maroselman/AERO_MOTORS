using AeroMotors.Data;
using AeroMotors.Models;
using Microsoft.AspNetCore.Mvc;

namespace AeroMotors.Controllers;

public class ContactController(AeroDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(Enquiry enquiry)
    {
        if (!ModelState.IsValid) return View(enquiry);

        enquiry.CreatedAt = DateTime.UtcNow;
        enquiry.Status = "New";
        db.Enquiries.Add(enquiry);
        await db.SaveChangesAsync();

        TempData["Success"] = "Your enquiry has been received. Our team will contact you soon.";
        return RedirectToAction(nameof(Index));
    }
}
