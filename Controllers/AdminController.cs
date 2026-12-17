using AeroMotors.Data;
using AeroMotors.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AeroMotors.Controllers;

// Portfolio demo dashboard. Add ASP.NET Core Identity and authorization before production use.
[Route("admin")]
public class AdminController(AeroDbContext db) : Controller
{
    [HttpGet("")]
    [HttpGet("dashboard")]
    public async Task<IActionResult> Index()
    {
        ViewBag.CarCount = await db.Cars.CountAsync();
        ViewBag.AvailableCount = await db.Cars.CountAsync(c => c.IsAvailable);
        ViewBag.EnquiryCount = await db.Enquiries.CountAsync();
        ViewBag.NewEnquiryCount = await db.Enquiries.CountAsync(e => e.Status == "New");
        ViewBag.LatestEnquiries = await db.Enquiries.OrderByDescending(e => e.CreatedAt).Take(6).ToListAsync();
        return View();
    }

    [HttpGet("cars")]
    public async Task<IActionResult> Cars() => View(await db.Cars.OrderByDescending(c => c.Id).ToListAsync());

    [HttpGet("cars/create")]
    public IActionResult CreateCar() => View("CarForm", new Car());

    [HttpPost("cars/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCar(Car car)
    {
        if (!ModelState.IsValid) return View("CarForm", car);
        db.Cars.Add(car);
        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Vehicle created successfully.";
        return RedirectToAction(nameof(Cars));
    }

    [HttpGet("cars/edit/{id:int}")]
    public async Task<IActionResult> EditCar(int id)
    {
        var car = await db.Cars.FindAsync(id);
        return car is null ? NotFound() : View("CarForm", car);
    }

    [HttpPost("cars/edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCar(int id, Car car)
    {
        if (id != car.Id) return BadRequest();
        if (!ModelState.IsValid) return View("CarForm", car);
        db.Cars.Update(car);
        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Vehicle updated successfully.";
        return RedirectToAction(nameof(Cars));
    }

    [HttpPost("cars/delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCar(int id)
    {
        var car = await db.Cars.FindAsync(id);
        if (car is not null) { db.Cars.Remove(car); await db.SaveChangesAsync(); }
        TempData["AdminMessage"] = "Vehicle deleted.";
        return RedirectToAction(nameof(Cars));
    }

    [HttpGet("enquiries")]
    public async Task<IActionResult> Enquiries() => View(await db.Enquiries.OrderByDescending(e => e.CreatedAt).ToListAsync());

    [HttpPost("enquiries/status/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateEnquiryStatus(int id, string status)
    {
        var enquiry = await db.Enquiries.FindAsync(id);
        if (enquiry is not null && new[] { "New", "Contacted", "Closed" }.Contains(status))
        {
            enquiry.Status = status;
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Enquiries));
    }
}
