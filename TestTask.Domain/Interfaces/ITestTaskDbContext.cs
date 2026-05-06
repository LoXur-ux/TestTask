using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using TestTask.Domain.Models;

namespace TestTask.Domain.Interfaces;

/// <summary>
/// Представление контекста БД.
/// </summary>
public interface ITestTaskDbContext
{
    /// <summary>
    /// Офисы.
    /// </summary>
    DbSet<Office> Offices { get; set; }

    DatabaseFacade Database { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Добавление сущностей через Bulk Insert.
    /// </summary>
    /// <typeparam name="T">Тип сущности.</typeparam>
    /// <param name="objects">Объекты.</param>
    /// <param name="cancellationToken">Токен отмены</param>
    Task BulkInsert<T>(List<T> objects, CancellationToken cancellationToken) where T : class;
}
