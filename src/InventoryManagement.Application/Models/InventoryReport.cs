using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Application.Models;

/// <summary>Everything the Reports page shows, worked out in one go.</summary>
/// <param name="TotalStockValue">Sum of quantity × price over all products.</param>
/// <param name="ByCategory">Stock value per category, largest first.</param>
/// <param name="Reorder">Low Stock and Out of Stock products, most urgent first.</param>
public record InventoryReport(
    decimal TotalStockValue,
    int ProductCount,
    int SupplierCount,
    IReadOnlyList<CategoryStockValue> ByCategory,
    IReadOnlyList<ReorderItem> Reorder);

/// <summary>One row of "stock value by category".</summary>
/// <param name="SharePercent">Share of the total stock value, 0–100, one decimal.</param>
public record CategoryStockValue(
    string Category,
    int ProductCount,
    decimal StockValue,
    decimal SharePercent);

/// <summary>A product that needs ordering, with who to order it from.</summary>
/// <param name="SuggestedOrder">Units to order to get back to twice the minimum (a "full" stock bar).</param>
public record ReorderItem(
    int ProductId,
    string Name,
    string? Sku,
    string Category,
    int Quantity,
    int MinStock,
    StockStatus Status,
    int SuggestedOrder,
    string Supplier,
    string? SupplierContact,
    string? SupplierEmail,
    string? SupplierPhone);
