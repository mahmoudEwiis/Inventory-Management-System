namespace InventoryManagement.Application.Models;

/// <summary>Why a delete did or didn't happen, so the page can say so.</summary>
public enum DeleteResult
{
    Deleted,
    NotFound,

    /// <summary>Other records still point at it (e.g. products in a category).</summary>
    InUse
}
