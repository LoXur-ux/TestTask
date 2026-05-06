using task.Middlewares;
using TestTask.Application;
using TestTask.Infrastructure;

namespace task;

public static class DependencyInjection
{
    public static IServiceCollection RegisterApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.RegisterInfrastructure(configuration);
        services.RegisterApplication();

        services.AddScoped<RequestLoggerMiddleware>();

        return services;
    }
}
