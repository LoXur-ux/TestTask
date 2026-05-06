using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TestTask.Domain.Interfaces;
using TestTask.Domain.Models;

namespace TestTask.Infrastructure;

/// <summary>
/// Контекст базы данных.
/// </summary>
public class TestTaskDbContext : DbContext, ITestTaskDbContext
{
    /// <summary>
    /// Офисы.
    /// </summary>
    public DbSet<Office> Offices { get; set; }

    public TestTaskDbContext(DbContextOptions<TestTaskDbContext> options)
    : base(options)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public async Task BulkInsert<T>(List<T> objects, CancellationToken cancellationToken) where T : class
    {
        await this.BulkInsertOrUpdateAsync(
            objects,
            bulkConfig: new BulkConfig
            {
                SetOutputIdentity = true,
            },
            cancellationToken: cancellationToken);
    }
}
