
// Main Applications
var builder = WebApplication.CreateBuilder(args);

// Services

// App
var app = builder.Build();

// Middlewares

// Running the main application
app.MapControllers();
app.Run();