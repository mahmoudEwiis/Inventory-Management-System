using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Domain.Entities;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    /// <summary>Units currently in the warehouse.</summary>
    public int Quantity { get; set; }

    /// <summary>Below this quantity the product counts as low stock.</summary>
    public int MinStock { get; set; }

    public decimal Price { get; set; }

    public ProductUnit Unit { get; set; } = ProductUnit.Piece;

    public string Supplier { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    /// <summary>
    /// Read-only and calculated, so EF Core does not map it to a column.
    /// </summary>
    public StockStatus Status => Quantity switch
    {
        <= 0 => StockStatus.OutOfStock,
        _ when Quantity < MinStock => StockStatus.LowStock,
        _ => StockStatus.InStock
    };
}
