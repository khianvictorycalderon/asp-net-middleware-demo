using asp_net_middleware_demo.Extensions;
using asp_net_middleware_demo.Middlewares;

// Main Applications
var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddApiCors(builder.Configuration);
builder.Services.AddControllers();

// App
var app = builder.Build();

// Middlewares
app.UseApiCors();
app.UseMiddleware<ApiKeyMiddleware>();
app.MapControllers();

// Running the main application
app.Run();