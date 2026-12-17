using Microsoft.AspNetCore.Mvc;

namespace AeroMotors.Controllers;

public class ServicesController : Controller
{
    public IActionResult Index() => View();
}
