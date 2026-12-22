namespace InventoryManagement.Domain.Enums;

/// <summary>Why a product's quantity changed. Stored as text, so don't rename the values.</summary>
public enum StockReason
{
    // Stock coming in
    Received,
    CustomerReturn,

    // Stock going out
    Sold,
    Damaged,
    Lost,
    Expired,

    /// <summary>Someone counted the shelf; the change is the difference.</summary>
    Count,

    // Written by the app, never picked in the form

    /// <summary>The quantity a product started with.</summary>
    Opening,

    /// <summary>Undoes an earlier movement.</summary>
    Reversal
}

/// <summary>Which reasons a person can pick, and which way each one moves the stock.</summary>
public static class StockReasons
{
    public static readonly IReadOnlyList<StockReason> Adding = [StockReason.Received, StockReason.CustomerReturn];

    public static readonly IReadOnlyList<StockReason> Removing =
        [StockReason.Sold, StockReason.Damaged, StockReason.Lost, StockReason.Expired];

    public static bool CanBePicked(this StockReason reason) =>
        reason == StockReason.Count || Adding.Contains(reason) || Removing.Contains(reason);
}
