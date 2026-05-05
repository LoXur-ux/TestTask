using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestTask.Domain.Models;

namespace TestTask.Infrastructure.EntityConfigurations;

/// <summary>
/// Конфигурация <see cref="Office"/>.
/// </summary>
internal class OfficeConfiguration : IEntityTypeConfiguration<Office>
{
    public void Configure(EntityTypeBuilder<Office> builder)
    {
        builder.HasKey(o => o.Id);

        builder.HasIndex(o => o.Type);

        builder.OwnsOne(o => o.Coordinates);

        builder.Property(o => o.AddressRegion)
            .HasMaxLength(256)
            .IsRequired(false);

        builder.Property(o => o.AddressStreet)
            .HasMaxLength(256)
            .IsRequired(false);

        builder.Property(o => o.AddressHouseNumber)
            .HasMaxLength(256)
            .IsRequired(false);

        builder.Property(o => o.AddressApartment)
            .IsRequired(false);
    }
}
