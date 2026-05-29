namespace asp_net_middleware_demo.Extensions;

public static class CorsExtensions
{
    public static string PolicyName = "ApiCors";

    public static IServiceCollection AddApiCors(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var origins = configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? Array.Empty<string>();
    }
}