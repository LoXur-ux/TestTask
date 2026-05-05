using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TestTask.Domain.Interfaces;
using TestTask.Domain.Models;

namespace TestTask.Infrastructure;

/// <summary>
/// КОнтекст базы данных.
/// </summary>
public class TestTaskDbContext : DbContext, ITestTaskDbContext
{
    public DbSet<Office> Offices { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
