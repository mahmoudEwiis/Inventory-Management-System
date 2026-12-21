using System.Globalization;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Extensions;

/// <summary>
/// How a product looks on screen (labels, CSS classes, formatted price).
/// Kept in the Web layer because none of this is business logic.
/// </summary>
public static class ProductDisplayExtensions
{
    private static readonly CultureInfo PriceCulture = CultureInfo.GetCultureInfo("en-US");

    /// <summary>An amount in the same currency format as prices, e.g. "$1,234.50".</summary>
    public static string Money(this decimal value) => value.ToString("C2", PriceCulture);

    /// <summary>"In Stock", "Low Stock" or "Out of Stock", in the current language.</summary>
    public static string StatusLabel(this StockStatus status, IStringLocalizer L) => status switch
    {
        StockStatus.InStock => L["In Stock"],
        StockStatus.LowStock => L["Low Stock"],
        StockStatus.OutOfStock => L["Out of Stock"],
        _ => status.ToString()
    };

    /// <summary>CSS class that colours the chip, tile and stock bar (see site.css).</summary>
    public static string StatusCss(this StockStatus status) => status switch
    {
        StockStatus.InStock => "status-in",
        StockStatus.LowStock => "status-low",
        _ => "status-out"
    };

    /// <summary>Label for the unit dropdown in the product form.</summary>
    public static string UnitLabel(this ProductUnit unit, IStringLocalizer L) => unit switch
    {
        ProductUnit.Piece => L["Piece"],
        ProductUnit.Kg => L["Kilogram (kg)"],
        ProductUnit.Liter => L["Liter (L)"],
        ProductUnit.Dozen => L["Dozen"],
        _ => unit.ToString()
    };

    /// <summary>"$2.99/kg", "$3.99/L", "$2.49" for a single piece.</summary>
    public static string FormattedPrice(this Product product, IStringLocalizer L)
    {
        var suffix = product.Unit switch
        {
            ProductUnit.Kg => L["/kg"].Value,
            ProductUnit.Liter => L["/L"].Value,
            ProductUnit.Dozen => L["/dozen"].Value,
            _ => ""
        };
        return product.Price.ToString("C2", PriceCulture) + suffix;
    }

    /// <summary>
    /// Width of the stock bar in percent. A full bar means twice the minimum or more,
    /// so a product right at its minimum shows a half bar.
    /// </summary>
    public static int StockBarPercent(this Product product)
    {
        if (product.Quantity <= 0)
        {
            return 0;
        }

        var fullAt = Math.Max(product.MinStock * 2, 1);
        return Math.Min(100, product.Quantity * 100 / fullAt);
    }

    /// <summary>First letters of the first two words, shown when a product has no image.</summary>
    public static string Initials(this Product product)
    {
        var letters = product.Name
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(word => char.ToUpperInvariant(word[0]));
        return string.Concat(letters);
    }
}
