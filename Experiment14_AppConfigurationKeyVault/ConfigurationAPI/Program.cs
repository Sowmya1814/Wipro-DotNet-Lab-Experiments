var builder = WebApplication.CreateBuilder(args);

// Register controller services
builder.Services.AddControllers();

// Build the application
var app = builder.Build();

// Map API controller endpoints
app.MapControllers();

// Start the application
app.Run();