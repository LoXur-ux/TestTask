using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestTask.Domain.Models;

namespace TestTask.Infrastructure.EntityConfigurations;

/// <summary>
/// Конфигурация <see cref="Phone"/>
/// </summary>
internal class PhoneConfiguration : IEntityTypeConfiguration<Phone>
{
    public void Configure(EntityTypeBuilder<Phone> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasIndex(p => p.PhoneNumber)
            .IsUnique();
        builder.Property(p => p.PhoneNumber)
            .HasMaxLength(18)
            .IsRequired();

        builder.Property(p => p.Additional)
            .HasMaxLength(1024)
            .IsRequired(false);

        builder.HasOne(p => p.Office)
            .WithMany(o => o.Phones)
            .HasForeignKey(p => p.OfficeId)
            .IsRequired();
    }
}
