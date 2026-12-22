namespace InventoryManagement.Web.Pages.Shared;

/// <summary>What _ListToolbar.cshtml draws above a list: filter tabs and a search box.</summary>
/// <param name="Show">The selected tab's value; null = the first tab ("All").</param>
public record ListToolbar(
    string TabsLabel,
    IReadOnlyList<ListTab> Tabs,
    string? Show,
    string? Search,
    string SearchLabel);

/// <param name="Value">Sent as ?show=…; null for "All".</param>
public record ListTab(string? Value, string Label, int Count);
