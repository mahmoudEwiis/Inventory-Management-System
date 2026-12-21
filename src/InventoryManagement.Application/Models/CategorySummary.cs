namespace InventoryManagement.Application.Models;

/// <summary>A category for the list page, with how many products use it.</summary>
public record CategorySummary(int Id, string Name, string? Description, int ProductCount);
