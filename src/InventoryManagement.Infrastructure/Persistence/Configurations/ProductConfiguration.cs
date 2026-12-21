using InventoryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.Infrastructure.Persistence.Configurations;

/// <summary>
/// Database rules for Product. Kept here, not as attributes on the entity,
/// so the Domain layer stays free of EF Core.
/// </summary>
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Sku)
            .HasMaxLength(50);

        // Two products can't share a SKU. The filter lets many products have no SKU (NULL).
        builder.HasIndex(p => p.Sku)
            .IsUnique()
            .HasFilter("[Sku] IS NOT NULL");

        // Every product belongs to one category. Restrict: a category that still
        // has products can't be deleted (the service checks first and says why).
        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Same rule for suppliers: one with products can't be deleted.
        builder.HasOne(p => p.Supplier)
            .WithMany(s => s.Products)
            .HasForeignKey(p => p.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.Price)
            .HasPrecision(18, 2);

        // Stored as text ("Kg", "Liter") so the table is readable in SSMS.
        builder.Property(p => p.Unit)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.ImageUrl)
            .HasMaxLength(500);

        // Status is calculated from Quantity and MinStock, so it has no column.
        builder.Ignore(p => p.Status);
    }
}
