namespace asp_net_middleware_demo.Middlewares;

public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;

    public ApiKeyMiddleware (RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Apply only to /api/response route
        if (context.Request.Path.StartsWithSegments("/api/response"))
        {
            if (!context.Request.Headers.TryGetValue("ApiKey", out var apiKey))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsJsonAsync(new { message = "API Key missing"});
                return;
            }

            if (!int.TryParse(apiKey, out int key) || key % 2 != 0)
            {
                context.Response.StatusCode = 403;
                await context.Response.WriteAsJsonAsync(new { message = "Invalid API KEY!"});
                return;
            }
        }

        await _next(context);
    }
}