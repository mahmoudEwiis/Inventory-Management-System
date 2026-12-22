using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Application.Models;

/// <summary>What the Adjust Stock form asks for.</summary>
/// <param name="Quantity">
/// Units added or removed (always positive; the reason decides which), or for
/// <see cref="StockReason.Count"/> the quantity found on the shelf.
/// </param>
/// <param name="ExpectedQuantity">
/// The quantity the person saw. A count is refused if it has changed since,
/// so it can't silently wipe out someone else's movement.
/// </param>
public record StockAdjustment(
    int ProductId,
    StockReason Reason,
    int Quantity,
    int ExpectedQuantity,
    string? Reference,
    string? Note);

public enum StockChangeStatus
{
    Done,

    /// <summary>No such product or movement (or its product was deleted).</summary>
    NotFound,

    /// <summary>It would leave less than zero.</summary>
    NotEnoughStock,

    /// <summary>It would go over Product.MaxQuantity.</summary>
    TooMuchStock,

    /// <summary>The quantity changed while a count was being entered.</summary>
    QuantityChanged,

    /// <summary>Already reversed, or a kind that can't be (a reversal, or no change).</summary>
    CannotReverse
}

/// <param name="Quantity">The product's quantity now, changed or not.</param>
public record StockChangeResult(StockChangeStatus Status, int Quantity = 0);

/// <param name="FromUtc">Inclusive.</param>
/// <param name="ToUtc">Exclusive.</param>
/// <param name="Terms">Each must be in the product's name or SKU, the reference, the note or the person's name.</param>
public record StockHistoryFilter(
    DateTime? FromUtc,
    DateTime? ToUtc,
    StockReason? Reason,
    int? ProductId,
    IReadOnlyList<string> Terms);

public record StockHistoryPage(
    IReadOnlyList<StockMovementRow> Rows,
    int TotalCount,
    int Page,
    int PageCount);

/// <summary>A movement as the history shows it.</summary>
/// <param name="ProductId">Null when the product was deleted.</param>
public record StockMovementRow(
    int Id,
    DateTime CreatedAtUtc,
    int? ProductId,
    string ProductName,
    string? ProductSku,
    StockReason Reason,
    int Change,
    int BalanceAfter,
    string? Reference,
    string? Note,
    string CreatedBy,
    int? ReversesId,
    bool IsReversed)
{
    public bool CanReverse =>
        ProductId is not null && !IsReversed && Change != 0 && Reason != StockReason.Reversal;
}
