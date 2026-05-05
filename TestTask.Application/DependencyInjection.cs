using Microsoft.Extensions.DependencyInjection;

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
        return services;
    }

}
