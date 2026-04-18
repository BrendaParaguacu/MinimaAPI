using System.Text.Json.Serialization;
using minimal.Application.DependencyInjection;
using minimal.Infrastructure.Security.DependencyInjection;
using minimal.API.Middleware;
using minimal.Infrastructure.Security.InfrastructureDependencyInjection;
using Microsoft.EntityFrameworkCore;
using minimal.Infrastructure.Context;

namespace minimal.API;

public class ApiProgram
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        ConfigureServices(builder);

        var app = builder.Build();

        ConfigurePipeline(app);

        app.Run();
    }

    private static void ConfigureServices(WebApplicationBuilder builder)
    {
        var services = builder.Services;
        var configuration = builder.Configuration;

        // ✔ Application
        services.AddApplication();

        // ✔ Infrastructure (Db + repos + services)
        services.AddInfrastructure(configuration);

        // ✔ Auth / CORS
        services.RegisterAuthentication(configuration);
        services.RegisterCORS(configuration);

        // ✔ API
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition =
                    JsonIgnoreCondition.WhenWritingNull;

                options.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter());
            });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
    }

    private static void ConfigurePipeline(WebApplication app)
    {
        var env = app.Environment;

        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseMiddleware<ExceptionMiddleware>();

        app.UseHttpsRedirection();

        app.UseCors("CorsPolicy");

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
    }
}