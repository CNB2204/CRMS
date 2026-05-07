using CRMS.Api.Data;
using CRMS.Shared;
using Microsoft.EntityFrameworkCore;
using CRMS.Api.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Move the EnsureCreated block HERE, immediately after Build()
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "CRMS API V1");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();

// GET /cars - Retrieve all cars from the database
app.MapGet("/cars", async (AppDbContext db) =>
{
    var cars = await db.Cars.ToListAsync();
    return Results.Ok(cars);
})
.WithName("GetAllCars")
.WithOpenApi();

// POST /cars - Add a new car (Admin only logic)
app.MapPost("/cars", async (Car car, AppDbContext db) =>
{
    // Basic validation
    if (string.IsNullOrEmpty(car.Make) || string.IsNullOrEmpty(car.Model))
        return Results.BadRequest("Make and Model are required.");

    db.Cars.Add(car);
    await db.SaveChangesAsync();

    return Results.Created($"/cars/{car.Id}", car);
})
.WithName("AddCar")
.WithOpenApi();

// POST /auth/register - Create a new user account
app.MapPost("/auth/register", async (User user, AppDbContext db) =>
{
    var cleanUsername = user.Username.Trim();
    if (await db.Users.AnyAsync(u => u.Username.ToLower() == cleanUsername.ToLower()))
        return Results.BadRequest("Username is already taken.");
    if (user.PasswordHash.Length < 20)
    {
        user.PasswordHash = HashHelper.HashPassword(user.PasswordHash);
    }

    if (string.IsNullOrEmpty(user.Role)) user.Role = "Customer";

    db.Users.Add(user);
    await db.SaveChangesAsync();
    return Results.Ok("User registered successfully!");
})
.WithName("RegisterUser")
.WithOpenApi();

app.MapPost("/seed", async (AppDbContext db) =>
{
    // Check if we already seeded to avoid duplicates
    if (await db.Cars.AnyAsync() || await db.Users.AnyAsync())
        return Results.BadRequest("Database already has data!");

    // 1. Seed Users (Admin, Staff, Customer)
    // IMPORTANT: Use your HashHelper here so they can actually log in!
    db.Users.AddRange(new List<User>
    {
        new User {
            Username = "admin",
            PasswordHash = HashHelper.HashPassword("Admin123!"),
            Role = "Admin",
            FullName = "System Administrator",
            Email = "admin@crms.com",
            Phone = "555-0101",
            CreatedAt = DateTime.UtcNow
        },
        new User {
            Username = "staff",
            PasswordHash = HashHelper.HashPassword("Staff123!"),
            Role = "Staff",
            FullName = "Main Office Staff",
            Email = "staff@crms.com",
            Phone = "555-0102",
            CreatedAt = DateTime.UtcNow
        },
        new User {
            Username = "customer",
            PasswordHash = HashHelper.HashPassword("Customer123!"),
            Role = "Customer",
            FullName = "Test Customer",
            Email = "test@gmail.com",
            Phone = "555-0103",
            CreatedAt = DateTime.UtcNow
        }
    });

    // 2. Seed Cars (Your existing logic)
    db.Cars.AddRange(new List<Car>
    {
        new Car { Make = "Toyota", Model = "Camry", Year = 2024, Category = "Standard", DailyRate = 50.00m, LicencePlate = "T-123", Colour = "Silver", Status = "Available" },
        new Car { Make = "Ford", Model = "F-150", Year = 2023, Category = "Truck", DailyRate = 85.00m, LicencePlate = "F-999", Colour = "Black", Status = "Available" },
        new Car { Make = "Honda", Model = "Civic", Year = 2022, Category = "Standard", DailyRate = 45.00m, LicencePlate = "H-456", Colour = "White", Status = "Available" }
    });

    await db.SaveChangesAsync();
    return Results.Ok("Users and Cars seeded successfully!");
});

// POST /auth/login - Validate user credentials
app.MapPost("/auth/login", async (LoginRequest login, AppDbContext db) =>
{
    var username = login.Username.Trim().ToLower();
    var user = await db.Users.FirstOrDefaultAsync(u => u.Username.ToLower() == username);

    if (user == null) return Results.Unauthorized();

    // Verification logic using our Helper
    if (HashHelper.VerifyPassword(login.Password, user.PasswordHash))
    {
        // Success: Create a clean object to return to WinForms
        return Results.Ok(new
        {
            Id = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            Role = user.Role
        });
    }

    return Results.Unauthorized();
})
.WithName("Login")
.WithOpenApi();

app.MapGet("/auth/users", async (AppDbContext db) =>
{
    var users = await db.Users.ToListAsync();
    return Results.Ok(users);
})
.WithName("GetAllUsers")
.WithOpenApi();

// POST /bookings - Creates a booking with "Pending" status
app.MapPost("/bookings", async (CRMS.Shared.Rental rental, AppDbContext db) =>
{
    // 1. Check if the car exists
    var car = await db.Cars.FindAsync(rental.CarId);
    if (car == null) return Results.NotFound("Car not found.");

    var overlappingBooking = await db.Rentals.AnyAsync(r =>
        r.CarId == rental.CarId &&
        (r.Status == "Approved" || r.Status == "Active" || r.Status == "Pending") &&
        (
            (rental.StartDate >= r.StartDate && rental.StartDate < r.EndDate) ||
            (rental.EndDate > r.StartDate && rental.EndDate <= r.EndDate) ||
            (rental.StartDate <= r.StartDate && rental.EndDate >= r.EndDate)
        )
    );

    if (overlappingBooking)
    {
        return Results.Conflict("This car is already booked for the selected dates.");
    }
    var days = (rental.EndDate - rental.StartDate).Days;
    if (days <= 0) days = 1;
    rental.TotalCost = days * car.DailyRate;
    rental.Status = "Pending";

    db.Rentals.Add(rental);
    await db.SaveChangesAsync();

    return Results.Created($"/bookings/{rental.Id}", rental);
})
.WithName("CreateBooking")
.WithOpenApi();

app.MapDelete("/cars/{id}", async (int id, AppDbContext db) =>
{
    var car = await db.Cars.FindAsync(id);
    if (car == null) return Results.NotFound();

    db.Cars.Remove(car);
    await db.SaveChangesAsync();
    return Results.NoContent();
})
.WithName("DeleteCar")
.WithOpenApi();

// PUT /bookings/{id}/approve
app.MapPut("/bookings/{id}/approve", async (int id, AppDbContext db) =>
{
    var booking = await db.Rentals.FindAsync(id);
    if (booking == null) return Results.NotFound();

    // Logic: Only allow if currently Pending
    if (booking.Status != "Pending") return Results.BadRequest("Only pending bookings can be approved.");

    booking.Status = "Approved";

    // Also mark the Car as Rented so it disappears/shows as rented for others
    var car = await db.Cars.FindAsync(booking.CarId);
    if (car != null) car.Status = "Rented";

    await db.SaveChangesAsync();
    return Results.Ok(booking);
})
.WithName("ApproveBooking")
.WithOpenApi();

// PUT /bookings/{id}/reject
app.MapPut("/bookings/{id}/reject", async (int id, AppDbContext db) =>
{
    var booking = await db.Rentals.FindAsync(id);
    if (booking == null) return Results.NotFound();

    if (booking.Status != "Pending") return Results.BadRequest("Only pending bookings can be rejected.");

    booking.Status = "Rejected";
    await db.SaveChangesAsync();
    return Results.Ok(booking);
})
.WithName("RejectBooking")
.WithOpenApi();

// GET /bookings - Get all bookings (For Admin/Staff)
app.MapGet("/bookings", async (AppDbContext db) =>
    await db.Rentals.ToListAsync());

app.MapGet("/bookings/my", async (int userId, AppDbContext db) =>
    await db.Rentals.Where(r => r.UserId == userId).ToListAsync())
.WithName("GetMyBookings")
.WithOpenApi();

app.MapDelete("/bookings/{id}", async (int id, AppDbContext db) =>
{
    var booking = await db.Rentals.FindAsync(id);
    if (booking == null) return Results.NotFound();

    // The requirement says only "Pending" bookings can be cancelled
    if (booking.Status != "Pending")
    {
        return Results.BadRequest("Only pending bookings can be cancelled.");
    }

    db.Rentals.Remove(booking);
    await db.SaveChangesAsync();
    return Results.NoContent();
})
    .WithName("CancelBooking")
    .WithOpenApi();


app.MapPut("/cars/{id}", async (int id, Car updatedCar, AppDbContext db) =>
{
    var car = await db.Cars.FindAsync(id);
    if (car == null) return Results.NotFound();

    car.Make = updatedCar.Make;
    car.Model = updatedCar.Model;
    car.Year = updatedCar.Year;
    car.DailyRate = updatedCar.DailyRate;
    car.Status = updatedCar.Status;

    await db.SaveChangesAsync();
    return Results.Ok(car);
})
.WithName("UpdateCar")
.WithOpenApi();

app.MapPut("/bookings/{id}/complete", async (int id, AppDbContext db) =>
{
    
    var booking = await db.Rentals.Include(b => b.Car).FirstOrDefaultAsync(b => b.Id == id);

    if (booking == null) return Results.NotFound("Booking not found.");

    if (booking.Status != "Approved" && booking.Status != "Active")
    {
        return Results.BadRequest($"Cannot complete a booking with status: {booking.Status}");
    }

    booking.Status = "Completed";

    if (booking.Car != null)
    {
        booking.Car.Status = "Available";
    }

    await db.SaveChangesAsync();
    return Results.Ok("Rental marked as completed successfully.");
})
.WithName("CompleteBooking")
.WithOpenApi();

app.Run();

// Simple helper class for the login request body
public record LoginRequest(string Username, string Password);