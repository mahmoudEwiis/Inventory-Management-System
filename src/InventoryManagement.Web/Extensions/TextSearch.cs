using System.Text.RegularExpressions;

namespace InventoryManagement.Web.Extensions;

/// <summary>
/// The search used by every list: each word (or "quoted phrase") must appear
/// somewhere in the row's texts, ignoring case. The same rule DataTables uses
/// for the product table in the browser.
/// </summary>
public static partial class TextSearch
{
    /// <summary>True when the search is empty or every term is in one of the texts.</summary>
    public static bool Matches(string? search, params string?[] texts)
    {
        var text = string.Join("  ", texts);
        return Terms(search).All(term => text.Contains(term, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>"fresh "greek yogurt"" → ["fresh", "greek yogurt"].</summary>
    private static IEnumerable<string> Terms(string? search) =>
        TermPattern().Matches(search ?? "")
            .Select(m => m.Value.Trim('"'))
            .Where(term => term.Length > 0);

    [GeneratedRegex("\"[^\"]*\"|\\S+")]
    private static partial Regex TermPattern();
}
