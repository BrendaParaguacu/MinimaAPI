using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace minimal.Infrastructure.Security.DependencyInjection;

public static class CorsDependencyInjection
{
    public static IServiceCollection RegisterCORS(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var origins = configuration["Cors:Origins"]?.Split(";");

        services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicy", policy =>
            {
                policy.WithOrigins(origins ?? [])
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            });
        });

        return services;
    }
}