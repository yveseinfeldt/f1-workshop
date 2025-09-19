using F1Api.Data;
using F1Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Entity Framework
var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=postgres;Database=f1workshop;Username=f1user;Password=f1pass";

builder.Services.AddDbContext<F1Context>(options =>
    options.UseNpgsql(connectionString));

// Add custom services
builder.Services.AddHttpClient<OpenF1Service>();
builder.Services.AddScoped<OpenF1Service>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");

// Ensure database is created with retry logic
var maxRetries = 10;
var retryCount = 0;

while (retryCount < maxRetries)
{
    try
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<F1Context>();
        
        Console.WriteLine($"Attempting to connect to database (attempt {retryCount + 1}/{maxRetries})...");
        await context.Database.EnsureCreatedAsync();
        
        // Seed data if empty
        if (!await context.CarSetups.AnyAsync())
        {
            Console.WriteLine("Seeding database with initial data...");
            await context.CarSetups.AddRangeAsync(
                new CarSetup 
                { 
                    Team = "Red Bull Racing", 
                    Driver = "Max Verstappen",
                    FrontWing = 11,
                    RearWing = 8,
                    Differential = 50,
                    Suspension = "Medium"
                },
                new CarSetup 
                { 
                    Team = "Ferrari", 
                    Driver = "Charles Leclerc",
                    FrontWing = 12,
                    RearWing = 9,
                    Differential = 55,
                    Suspension = "Stiff"
                },
                new CarSetup 
                { 
                    Team = "Mercedes", 
                    Driver = "Lewis Hamilton",
                    FrontWing = 10,
                    RearWing = 7,
                    Differential = 48,
                    Suspension = "Soft"
                }
            );
            await context.SaveChangesAsync();
            Console.WriteLine("Database seeded successfully!");
        }
        
        Console.WriteLine("Database connection successful!");
        break;
    }
    catch (Exception ex)
    {
        retryCount++;
        Console.WriteLine($"Database connection failed (attempt {retryCount}/{maxRetries}): {ex.Message}");
        
        if (retryCount >= maxRetries)
        {
            Console.WriteLine("Max retries reached. Exiting...");
            throw;
        }
        
        Console.WriteLine("Waiting 5 seconds before retry...");
        await Task.Delay(5000);
    }
}

// Don't redirect to HTTPS in development
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

Console.WriteLine("Starting F1 API on port 8080...");
app.Run();