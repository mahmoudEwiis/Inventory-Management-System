using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Domain.Entities;

public class Product
{
    /// <summary>The most units a product can have.</summary>
    public const int MaxQuantity = 1_000_000;

    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Stock Keeping Unit: the product's own code, e.g. "FRT-BAN-001".
    /// Optional (products added before it existed have none) but unique when set.
    /// </summary>
    public string? Sku { get; set; }

    public int CategoryId { get; set; }

    /// <summary>Loaded by the service when it reads products; not set when saving (CategoryId is enough).</summary>
    public Category Category { get; set; } = null!;

    /// <summary>Units currently in the warehouse. Changed only by a <see cref="StockMovement"/>.</summary>
    public int Quantity { get; set; }

    /// <summary>Below this quantity the product counts as low stock.</summary>
    public int MinStock { get; set; }

    public decimal Price { get; set; }

    public ProductUnit Unit { get; set; } = ProductUnit.Piece;

    public int SupplierId { get; set; }

    /// <summary>Loaded by the service when it reads products; not set when saving (SupplierId is enough).</summary>
    public Supplier Supplier { get; set; } = null!;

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
