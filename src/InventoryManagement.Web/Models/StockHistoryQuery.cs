using InventoryManagement.Application.Models;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Web.Extensions;
using InventoryManagement.Web.Localization;

namespace InventoryManagement.Web.Models;

/// <summary>
/// The Stock History filter as it appears in the address (?from=…&amp;reason=…).
/// The page and the export both read it, so the file matches the list.
/// </summary>
public class StockHistoryQuery
{
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public StockReason? Reason { get; set; }

    /// <summary>A product's id: only its movements.</summary>
    public int? Product { get; set; }

    public string? Search { get; set; }

    public bool IsEmpty =>
        From is null && To is null && Reason is null && Product is null && string.IsNullOrWhiteSpace(Search);

    public StockHistoryFilter ToFilter(AppTimeZone timeZone) => new(
        IsUsable(From) ? timeZone.StartOfDayUtc(From!.Value) : null,
        // "To" includes that whole day.
        IsUsable(To) ? timeZone.StartOfDayUtc(To!.Value.AddDays(1)) : null,
        Reason,
        Product,
        TextSearch.Terms(Search).ToList());

    /// <summary>For links: the filter as route values, without the empty ones.</summary>
    public Dictionary<string, string> ToRouteValues()
    {
        var values = new Dictionary<string, string>();
        if (From is { } from) values["from"] = from.ToString("yyyy-MM-dd");
        if (To is { } to) values["to"] = to.ToString("yyyy-MM-dd");
        if (Reason is { } reason) values["reason"] = reason.ToString();
        if (Product is { } product) values["product"] = product.ToString();
        if (!string.IsNullOrWhiteSpace(Search)) values["search"] = Search;
        return values;
    }

    // Half-typed years (0002) would only find everything or nothing.
    private static bool IsUsable(DateOnly? day) => day is { Year: >= 1900 and <= 9000 };
}
