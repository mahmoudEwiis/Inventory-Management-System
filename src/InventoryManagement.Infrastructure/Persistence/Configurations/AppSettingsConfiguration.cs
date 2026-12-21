using InventoryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.Infrastructure.Persistence.Configurations;

public class AppSettingsConfiguration : IEntityTypeConfiguration<AppSettings>
{
    public void Configure(EntityTypeBuilder<AppSettings> builder)
    {
        builder.ToTable("AppSettings");

        builder.HasKey(s => s.Id);

        // Always row 1, so not an identity column.
        builder.Property(s => s.Id)
            .ValueGeneratedNever();

        builder.Property(s => s.DefaultLanguage)
            .IsRequired()
            .HasMaxLength(10);

        // The migration creates the one row, starting in English.
        builder.HasData(new AppSettings { Id = AppSettings.SingleRowId, DefaultLanguage = "en" });
    }
}
