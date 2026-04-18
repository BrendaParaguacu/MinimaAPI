using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using minimal.Application.Services;
using minimal.Domain.Interfaces;

namespace minimal.Application.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<ProductService>();

        return services;
    }
}
