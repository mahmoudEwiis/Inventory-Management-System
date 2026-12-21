using InventoryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace InventoryManagement.Web.Extensions;

public static class CategoryOptionsExtensions
{
    /// <summary>The key _ProductFormFields reads the category dropdown's items from.</summary>
    public const string ViewDataKey = "CategoryOptions";

    /// <summary>
    /// Puts the categories into ViewData for the product form's dropdown.
    /// Pages call it on GET and again before showing the form after a failed POST.
    /// </summary>
    public static async Task LoadCategoryOptionsAsync(
        this ViewDataDictionary viewData,
        ICategoryService categoryService,
        CancellationToken cancellationToken)
    {
        var categories = await categoryService.GetAllAsync(cancellationToken);
        viewData[ViewDataKey] = categories
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToList();
    }
}
