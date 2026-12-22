using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Domain.Entities;

/// <summary>
/// One change of a product's quantity. Movements are only ever added: a mistake
/// is undone by a second movement (see <see cref="ReversesId"/>), so the history
/// always explains the current quantity.
/// </summary>
public class StockMovement
{
    public int Id { get; set; }

    /// <summary>Null once the product has been deleted; its history stays.</summary>
    public int? ProductId { get; set; }

    public Product? Product { get; set; }

    /// <summary>The name and SKU at the time, for when the product is gone.</summary>
    public string ProductName { get; set; } = string.Empty;

    public string? ProductSku { get; set; }

    public StockReason Reason { get; set; }

    /// <summary>+50 or -20. Zero only for a count that matched.</summary>
    public int Change { get; set; }

    /// <summary>The product's quantity after this movement.</summary>
    public int BalanceAfter { get; set; }

    /// <summary>A document number, e.g. an invoice. Optional.</summary>
    public string? Reference { get; set; }

    public string? Note { get; set; }

    /// <summary>UTC.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Who did it, as shown at the time (users can be renamed or removed).</summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>For a reversal: the movement it undoes.</summary>
    public int? ReversesId { get; set; }

    public StockMovement? Reverses { get; set; }
}
