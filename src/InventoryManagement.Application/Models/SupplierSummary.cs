namespace InventoryManagement.Application.Models;

/// <summary>A supplier for the list page, with how many products come from it.</summary>
public record SupplierSummary(
    int Id,
    string Name,
    string? ContactName,
    string? Email,
    string? Phone,
    int ProductCount);
