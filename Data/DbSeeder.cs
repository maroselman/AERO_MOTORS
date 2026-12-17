using AeroMotors.Models;

namespace AeroMotors.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AeroDbContext db)
    {
        if (db.Cars.Any()) return;

        db.Cars.AddRange(
            new Car { Name="911 Carrera", Brand="Porsche", Category="Sport", Year=2025, Price=128000, ImageUrl="https://images.unsplash.com/photo-1503376780353-7e6692767b70?auto=format&fit=crop&w=1400&q=85", Description="A timeless sports car with a focused driver experience, unmistakable proportions and everyday usability.", Horsepower="388 HP", Acceleration="3.9 SEC", Drivetrain="RWD", IsFeatured=true },
            new Car { Name="Huracán EVO", Brand="Lamborghini", Category="Supercar", Year=2024, Price=249000, ImageUrl="https://images.unsplash.com/photo-1511919884226-fd3cad34687c?auto=format&fit=crop&w=1400&q=85", Description="A dramatic naturally aspirated supercar built around sharp responses and unmistakable Italian design.", Horsepower="631 HP", Acceleration="2.9 SEC", Drivetrain="AWD", IsFeatured=true },
            new Car { Name="AMG GT", Brand="Mercedes-Benz", Category="Sport", Year=2025, Price=136000, ImageUrl="https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=1400&q=85", Description="A grand touring machine blending precision, comfort and muscular performance.", Horsepower="577 HP", Acceleration="3.1 SEC", Drivetrain="RWD", IsFeatured=true },
            new Car { Name="Range Rover Sport", Brand="Land Rover", Category="SUV", Year=2025, Price=84000, ImageUrl="https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?auto=format&fit=crop&w=1400&q=85", Description="A refined performance SUV with commanding presence and all-terrain confidence.", Horsepower="523 HP", Acceleration="4.3 SEC", Drivetrain="AWD" },
            new Car { Name="720S", Brand="McLaren", Category="Supercar", Year=2023, Price=299000, ImageUrl="https://images.unsplash.com/photo-1544829099-b9a0c07fad1a?auto=format&fit=crop&w=1400&q=85", Description="Lightweight engineering and aerodynamic design come together in a pure supercar.", Horsepower="710 HP", Acceleration="2.8 SEC", Drivetrain="RWD" },
            new Car { Name="R8 V10 Performance", Brand="Audi", Category="Sport", Year=2023, Price=158000, ImageUrl="https://images.unsplash.com/photo-1600705722904-2e6a7b7e7b7e?auto=format&fit=crop&w=1400&q=85", Description="A distinctive mid-engine performance coupe with an unmistakable character.", Horsepower="602 HP", Acceleration="3.1 SEC", Drivetrain="AWD" }
        );
        await db.SaveChangesAsync();
    }
}
