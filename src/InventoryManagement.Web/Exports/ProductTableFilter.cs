using System.Globalization;
using System.Text.RegularExpressions;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Web.Extensions;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Exports;

/// <summary>
/// The product table's status tab, search box and sort, done on the server, so
/// an export holds the same rows in the same order as the table on screen.
/// It follows what products.js and DataTables do in the browser:
///  - search: every word (or "quoted phrase") must appear, ignoring case, in the
///    name, SKU, category, quantity, price, supplier or status label;
///  - sort: one column, ascending or descending.
/// </summary>
public static partial class ProductTableFilter
{
    /// <summary>Sort keys the Export link can send, one per sortable table column.</summary>
    public static readonly string[] SortKeys = ["name", "category", "quantity", "price", "supplier", "status"];

    public static IReadOnlyList<Product> Apply(
        IEnumerable<Product> products,
        string? status,
        string? search,
        string? sort,
        bool descending,
        IStringLocalizer L)
    {
        var rows = products;

        // An unknown status shows everything, like the tabs do.
        if (Enum.TryParse<StockStatus>(status, ignoreCase: false, out var wanted) && Enum.IsDefined(wanted))
        {
            rows = rows.Where(p => p.Status == wanted);
        }

        var terms = SearchTerms(search);
        if (terms.Count > 0)
        {
            rows = rows.Where(p =>
            {
                var text = SearchText(p, L);
                return terms.All(term => text.Contains(term, StringComparison.OrdinalIgnoreCase));
            });
        }

        return Sort(rows, sort, descending, L).ToList();
    }

    /// <summary>"fresh "greek yogurt"" → ["fresh", "greek yogurt"].</summary>
    private static List<string> SearchTerms(string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return [];
        }

        return TermPattern().Matches(search)
            .Select(m => m.Value.Trim('"'))
            .Where(term => term.Length > 0)
            .ToList();
    }

    // The same values the table searches (see "columns" in products.js). The price is
    // written the way JavaScript writes a number: 4 rather than 4.00.
    private static string SearchText(Product p, IStringLocalizer L) => string.Join("  ",
        p.Name + " " + (p.Sku ?? ""),
        p.Category.Name,
        p.Quantity.ToString(CultureInfo.InvariantCulture),
        p.Price.ToString("0.############", CultureInfo.InvariantCulture),
        p.Supplier.Name,
        p.Status.StatusLabel(L));

    // Equal values are ordered by their place in the API's list (by name), in the
    // sort's direction: DataTables reverses them too when sorting descending.
    private static IEnumerable<Product> Sort(IEnumerable<Product> rows, string? sort, bool descending, IStringLocalizer L)
    {
        var list = rows.ToList();
        var position = list.Select((p, i) => (p, i)).ToDictionary(x => x.p, x => x.i);

        IEnumerable<Product> By<TKey>(Func<Product, TKey> key, IComparer<TKey>? comparer = null) =>
            descending
                ? list.OrderByDescending(key, comparer).ThenByDescending(p => position[p])
                : list.OrderBy(key, comparer).ThenBy(p => position[p]);

        var text = StringComparer.OrdinalIgnoreCase;
        return sort switch
        {
            "category" => By(p => p.Category.Name, text),
            "quantity" => By(p => p.Quantity),
            "price" => By(p => p.Price),
            "supplier" => By(p => p.Supplier.Name, text),
            "status" => By(p => p.Status.StatusLabel(L), text),
            _ => By(p => p.Name + " " + (p.Sku ?? ""), text) // "name", the table's default
        };
    }

    [GeneratedRegex("\"[^\"]*\"|\\S+")]
    private static partial Regex TermPattern();
}
