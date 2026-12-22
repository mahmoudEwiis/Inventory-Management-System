using InventoryManagement.Application.Models;

namespace InventoryManagement.Application.Interfaces;

/// <summary>
/// The only way to change a product's quantity. Every change saves the new quantity
/// and a movement together, or neither.
/// </summary>
public interface IStockService
{
    Task<StockChangeResult> AdjustAsync(StockAdjustment adjustment, CancellationToken cancellationToken = default);

    /// <summary>Undoes a movement by adding the opposite one. Each movement can be reversed once.</summary>
    Task<StockChangeResult> ReverseAsync(int movementId, CancellationToken cancellationToken = default);

    /// <summary>One page of the history, newest first. A page past the end gives the last one.</summary>
    Task<StockHistoryPage> GetHistoryAsync(
        StockHistoryFilter filter, int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Every movement that matches, newest first (for the export).</summary>
    Task<IReadOnlyList<StockMovementRow>> GetAllHistoryAsync(
        StockHistoryFilter filter, CancellationToken cancellationToken = default);
}
