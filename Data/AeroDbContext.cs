using AeroMotors.Models;
using Microsoft.EntityFrameworkCore;

namespace AeroMotors.Data;

public class AeroDbContext(DbContextOptions<AeroDbContext> options) : DbContext(options)
{
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Enquiry> Enquiries => Set<Enquiry>();
}
