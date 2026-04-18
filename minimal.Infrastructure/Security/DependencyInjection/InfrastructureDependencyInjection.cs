using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using minimal.Domain.Interfaces;
using minimal.Infrastructure.Context;
using minimal.Infrastructure.Repository;
using minimal.Infrastructure.Security.Services;

namespace minimal.Infrastructure.Security.InfrastructureDependencyInjection;
public static class InfrastructureInfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<AppDbContext>();

        // Repositories
        services.AddScoped(typeof(IMinimalRepository<>), typeof(MinimalRepository<>));

        // External services
        services.AddScoped<ITokenService, TokenService>();

        return services;
    }
}