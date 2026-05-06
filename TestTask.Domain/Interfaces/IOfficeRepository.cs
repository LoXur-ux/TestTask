using TestTask.Domain.Models;

namespace TestTask.Domain.Interfaces;

/// <summary>
/// Сервис по работе с офисами.
/// </summary>
public interface IOfficeRepository
{
    /// <summary>
    /// Получить все офисы.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Все офисы.</returns>
    Task<List<Office>> GetAll(CancellationToken cancellationToken);

    /// <summary>
    /// Поиск офисов по названию города.
    /// </summary>
    /// <param name="city">Город.</param>
    /// <param name="region">Область.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список офисов в городе.</returns>
    Task<List<Office>> FindOfficesByCity(string city, string? region, CancellationToken cancellationToken);

    /// <summary>
    /// Найти идентификатор города по его названию.
    /// </summary>
    /// <param name="city">Город.</param>
    /// <param name="region">Область.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Идентификатор города.</returns>
    Task<int> FindCityIdByName(string city, string? region, CancellationToken cancellationToken);

    /// <summary>
    /// Очистка БД.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task ClearDatabase(CancellationToken cancellationToken);

    /// <summary>
    /// Добавление офисов.
    /// </summary>
    /// <param name="offices">Офисы.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddOffices(List<Office> offices, CancellationToken cancellationToken);
}
