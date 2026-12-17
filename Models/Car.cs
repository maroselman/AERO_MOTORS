using System.ComponentModel.DataAnnotations;

namespace AeroMotors.Models;

public class Car
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, StringLength(60)]
    public string Brand { get; set; } = "";

    [StringLength(30)]
    public string Category { get; set; } = "Sport";

    [Range(1900, 2100)]
    public int Year { get; set; }

    [Range(0, 1000000000)]
    public decimal Price { get; set; }

    [StringLength(30)]
    public string Currency { get; set; } = "USD";

    [StringLength(200)]
    public string ImageUrl { get; set; } = "";

    [StringLength(1000)]
    public string Description { get; set; } = "";

    [StringLength(40)]
    public string Horsepower { get; set; } = "";

    [StringLength(40)]
    public string Acceleration { get; set; } = "";

    [StringLength(40)]
    public string Drivetrain { get; set; } = "";

    public bool IsFeatured { get; set; } = false;
    public bool IsAvailable { get; set; } = true;
}
