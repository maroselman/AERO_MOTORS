using System.ComponentModel.DataAnnotations;

namespace AeroMotors.Models;

public class Enquiry
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string CustomerName { get; set; } = "";

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, StringLength(40)]
    public string Phone { get; set; } = "";

    [StringLength(100)]
    public string? VehicleInterest { get; set; }

    [StringLength(1500)]
    public string? Message { get; set; }

    [StringLength(30)]
    public string Status { get; set; } = "New";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
