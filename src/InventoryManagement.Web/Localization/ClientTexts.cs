namespace InventoryManagement.Web.Localization;

/// <summary>
/// Texts the JavaScript files show. _Layout sends them, translated, as window.i18n,
/// and the scripts read them with t("..."). A text used in JS must be listed here.
/// </summary>
public static class ClientTexts
{
    public static readonly string[] Keys =
    [
        // site.js: confirm popup defaults
        "Are you sure?",
        "Confirm",

        // products.js: table cells
        "SKU: {0}",
        "{0} units",
        "Min: {0}",
        "Edit",
        "Delete",
        "Edit {0}",
        "Delete {0}",

        // products.js: DataTables texts (_START_ etc. are filled in by DataTables)
        "Showing _START_–_END_ of _TOTAL_ products",
        "Showing 0 products",
        "(filtered from _MAX_)",
        "No products yet.",
        "No products match this filter.",
        "Loading products…",
        "Previous",
        "Next",
        "Previous page",
        "Next page",

        // products.js: delete
        "Delete product?",
        "\"{0}\" will be removed from the inventory. This can't be undone.",
        "Could not delete the product. Please try again."
    ];
}
