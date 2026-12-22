using InventoryManagement.Application.Models;

namespace InventoryManagement.Web.Pages.Shared;

/// <summary>What _StockMovements.cshtml shows.</summary>
/// <param name="ShowProduct">False on a product's own page.</param>
public record StockMovementsTable(IReadOnlyList<StockMovementRow> Rows, bool ShowProduct);
