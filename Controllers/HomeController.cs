using AeroMotors.Data;
using AeroMotors.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AeroMotors.Controllers;

public class HomeController(AeroDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            FeaturedCars = await db.Cars.Where(c => c.IsAvailable && c.IsFeatured).Take(3).ToListAsync()
        };
        return View(model);
    }

    public IActionResult About() => View();
    public IActionResult Error() => View();
}
