namespace InventoryManagement.Domain.Enums;

/// <summary>
/// Stock state of a product. Calculated from its quantity, never stored.
/// </summary>
public enum StockStatus
{
    InStock = 0,
    LowStock = 1,
    OutOfStock = 2
}
