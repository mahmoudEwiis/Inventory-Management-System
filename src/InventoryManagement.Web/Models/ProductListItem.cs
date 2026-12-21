using InventoryManagement.Domain.Entities;
using InventoryManagement.Web.Extensions;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Models;

/// <summary>
/// One product as the API returns it (GET api/product).
/// Raw values for sorting and filtering, plus ready-made display text so the
/// DataTables table looks exactly like the Razor table without repeating the
/// formatting rules in JavaScript. The entity itself is never sent as-is.
/// </summary>
public record ProductListItem(
    int Id,
    string Name,
    string? Sku,
    int CategoryId,
    string Category,
    int Quantity,
    int MinStock,
    decimal Price,
    string Unit,
    int SupplierId,
    string Supplier,
    string? ImageUrl,
    string Status,
    string StatusLabel,
    string StatusCss,
    string PriceText,
    int StockBarPercent,
    string Initials)
{
    /// <param name="L">Labels and the price text come back in the request's language.</param>
    public static ProductListItem FromEntity(Product p, IStringLocalizer L) => new(
        p.Id,
        p.Name,
        p.Sku,
        p.CategoryId,
        p.Category.Name,
        p.Quantity,
        p.MinStock,
        p.Price,
        p.Unit.ToString(),
        p.SupplierId,
        p.Supplier.Name,
        p.ImageUrl,
        p.Status.ToString(),
        p.Status.StatusLabel(L),
        p.Status.StatusCss(),
        p.FormattedPrice(L),
        p.StockBarPercent(),
        p.Initials());
}
