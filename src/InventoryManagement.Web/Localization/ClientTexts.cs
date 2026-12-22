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
        "Adjust stock",
        "Adjust stock for {0}",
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

        // products.js: the list could not be loaded
        "Could not load the products. Please try again.",

        // products.js: delete
        "Delete product?",
        "\"{0}\" will be removed from the inventory. This can't be undone. Its stock history stays.",
        "Could not delete the product. Please try again.",

        // sku-generate.js
        "Type the product name and choose a category first.",
        "Could not generate a code. Please try again.",

        // stock-form.js
        "Quantity",
        "Quantity you counted",
        "New quantity: {0}",
        "Only {0} in stock.",

        // validation-messages.js: jQuery Validation's own messages (from min, max and step on number inputs)
        "Please enter a valid number.",
        "Please enter a value greater than or equal to {0}.",
        "Please enter a value less than or equal to {0}.",
        "Please enter a multiple of {0}."
    ];
}
