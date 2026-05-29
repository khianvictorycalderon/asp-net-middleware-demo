
// Main Applications
var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();

// App
var app = builder.Build();

// Middlewares

// Running the main application
app.MapControllers();
app.Run();