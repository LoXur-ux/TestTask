using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;
using TestTask.Domain.Interfaces;
using TestTask.Infrastructure.Repositories;

namespace TestTask.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Регистрация сервисов инфраструктуры.
    /// </summary>
    /// <param name="services">Сервисы.</param>
    /// <param name="configuration">Конфигурация.</param>
    /// <returns>Обновленные сервисы.</returns>
    public static IServiceCollection RegisterInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<TestTaskDbContext>(options =>
        {
            options.UseNpgsql(
                configuration.GetConnectionString("psql"),
                npgsqlOptions =>
                {
                    //npgsqlOptions.MigrationsAssembly(Assembly.GetExecutingAssembly());
                    //npgsqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                });

#if DEBUG
            options.EnableSensitiveDataLogging();
            options.EnableDetailedErrors();
            options.LogTo(Console.WriteLine, LogLevel.Information);
#endif
        });

        services.AddScoped<ITestTaskDbContext, TestTaskDbContext>();
        services.AddScoped<IOfficeRepository, OfficeRepository>();

        return services;
    }
}
