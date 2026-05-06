using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestTask.Domain.Models;

namespace TestTask.Infrastructure.EntityConfigurations;

/// <summary>
/// конфигурация <see cref="City"/>/
/// </summary>
internal class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.HasKey(c => c.Id);

        builder.HasMany(c => c.Offices)
            .WithOne(o => o.City)
            .HasForeignKey(o => o.CityId);
    }
}
