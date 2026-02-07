var builder = WebApplication.CreateBuilder(args);

// Add CORS - Allow ALL for testing
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

var app = builder.Build();

// Use CORS
app.UseCors("AllowAll");

// Sample product data
var products = new[]
{
    new { Id = 1, Name = "Laptop", Price = 1200.50, Stock = 25, Category = new { Id = 101, Name = "Electronics" } },
    new { Id = 2, Name = "Headphones", Price = 50.00, Stock = 100, Category = new { Id = 102, Name = "Accessories" } },
    new { Id = 3, Name = "Monitor", Price = 300.75, Stock = 15, Category = new { Id = 101, Name = "Electronics" } },
    new { Id = 4, Name = "Keyboard", Price = 80.25, Stock = 50, Category = new { Id = 103, Name = "Peripherals" } },
    new { Id = 5, Name = "Mouse", Price = 25.99, Stock = 75, Category = new { Id = 103, Name = "Peripherals" } }
};

// API Endpoints
app.MapGet("/api/products", () =>
{
    return Results.Ok(new
    {
        Status = "success",
        Message = "Products retrieved successfully",
        Timestamp = DateTime.UtcNow,
        Data = products
    });
});

app.MapGet("/api/health", () =>
{
    return Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow });
});

app.MapGet("/", () => "InventoryHub API Server is running!");

app.Run();