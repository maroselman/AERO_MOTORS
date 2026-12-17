using AeroMotors.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AeroMotors.Controllers;

public class CarsController(AeroDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? category, string? q)
    {
        var query = db.Cars.Where(c => c.IsAvailable).AsQueryable();
        if (!string.IsNullOrWhiteSpace(category) && category != "All")
            query = query.Where(c => c.Category == category);
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(c => c.Name.Contains(q) || c.Brand.Contains(q));
        ViewBag.Category = category ?? "All";
        ViewBag.Query = q ?? "";
        return View(await query.OrderByDescending(c => c.IsFeatured).ThenBy(c => c.Brand).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var car = await db.Cars.FirstOrDefaultAsync(c => c.Id == id && c.IsAvailable);
        return car is null ? NotFound() : View(car);
    }
}
