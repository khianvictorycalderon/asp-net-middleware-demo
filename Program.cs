using asp_net_middleware_demo.Extensions;

// Main Applications
var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddApiCors(builder.Configuration);
builder.Services.AddControllers();

// App
var app = builder.Build();

// Middlewares
app.UseApiCors();
app.MapControllers();

// Running the main application
app.Run();