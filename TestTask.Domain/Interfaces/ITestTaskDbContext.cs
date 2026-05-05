using Microsoft.EntityFrameworkCore;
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
    public DbSet<Office> Offices { get; set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
