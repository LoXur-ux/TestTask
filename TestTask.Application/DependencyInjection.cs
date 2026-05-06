using Microsoft.Extensions.DependencyInjection;
using TestTask.Application.Interfaces;
using TestTask.Application.Services.JsonServices;
using TestTask.Application.Services.OfficeServices;
using TestTask.Domain.Interfaces;

namespace TestTask.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Регистрация уровня приложения.
    /// </summary>
    /// <param name="services">Сервисы.</param>
    /// <returns>Обновленные сервисы.</returns>
    public static IServiceCollection RegisterApplication(this IServiceCollection services)
    {
        services.AddScoped<IJsonService, JsonService>();
        services.AddScoped<IJsonConverter, JsonConverter>();

        services.AddScoped<IOfficeService, OfficeService>();

        return services;
    }

}
