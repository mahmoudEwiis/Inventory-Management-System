using InventoryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.Infrastructure.Persistence.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements");

        builder.HasKey(m => m.Id);

        // Deleting a product keeps its history, with the name and SKU saved on each row.
        builder.HasOne(m => m.Product)
            .WithMany()
            .HasForeignKey(m => m.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Property(m => m.ProductName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(m => m.ProductSku)
            .HasMaxLength(50);

        builder.Property(m => m.Reason)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(m => m.Reference)
            .HasMaxLength(100);

        builder.Property(m => m.Note)
            .HasMaxLength(300);

        builder.Property(m => m.CreatedBy)
            .IsRequired()
            .HasMaxLength(256);

        // Unique: a movement can be reversed only once, whatever the app does.
        builder.HasOne(m => m.Reverses)
            .WithOne()
            .HasForeignKey<StockMovement>(m => m.ReversesId)
            .OnDelete(DeleteBehavior.NoAction);

        // For the date filter.
        builder.HasIndex(m => m.CreatedAt);
    }
}
