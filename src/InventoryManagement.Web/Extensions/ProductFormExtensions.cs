using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Extensions;

/// <summary>
/// What the product pages (Create, Edit, Upsert) share around the category and
/// supplier dropdowns, so each page does it in one line.
/// </summary>
public static class ProductFormExtensions
{
    /// <summary>The ViewData keys _ProductFormFields reads the dropdowns' items from.</summary>
    public const string CategoryOptionsKey = "CategoryOptions";
    public const string SupplierOptionsKey = "SupplierOptions";

    /// <summary>
    /// Puts the categories and suppliers into ViewData for the form's dropdowns.
    /// Pages call it on GET and again before showing the form after a failed POST.
    /// </summary>
    public static async Task LoadProductFormOptionsAsync(
        this ViewDataDictionary viewData,
        ICategoryService categoryService,
        ISupplierService supplierService,
        CancellationToken cancellationToken)
    {
        var categories = await categoryService.GetAllAsync(cancellationToken);
        viewData[CategoryOptionsKey] = categories
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToList();

        var suppliers = await supplierService.GetAllAsync(cancellationToken);
        viewData[SupplierOptionsKey] = suppliers
            .Select(s => new SelectListItem(s.Name, s.Id.ToString()))
            .ToList();
    }

    /// <summary>
    /// Adds an error for a picked category or supplier that doesn't exist
    /// (deleted while the form was open, or a value edited in the HTML).
    /// </summary>
    public static async Task CheckProductReferencesAsync(
        this ModelStateDictionary modelState,
        ProductFormModel product,
        ICategoryService categoryService,
        ISupplierService supplierService,
        IStringLocalizer L,
        CancellationToken cancellationToken)
    {
        if (product.CategoryId is { } categoryId
            && !await categoryService.ExistsAsync(categoryId, cancellationToken))
        {
            modelState.AddModelError("Product.CategoryId", L["That category no longer exists. Choose another one."]);
        }

        if (product.SupplierId is { } supplierId
            && !await supplierService.ExistsAsync(supplierId, cancellationToken))
        {
            modelState.AddModelError("Product.SupplierId", L["That supplier no longer exists. Choose another one."]);
        }
    }
}
