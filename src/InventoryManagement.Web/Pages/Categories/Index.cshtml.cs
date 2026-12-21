using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using InventoryManagement.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Pages.Categories;

public class IndexModel : PageModel
{
    private readonly ICategoryService _categoryService;
    private readonly IStringLocalizer<SharedResource> L;

    public IndexModel(ICategoryService categoryService, IStringLocalizer<SharedResource> localizer)
    {
        L = localizer;
        _categoryService = categoryService;
    }

    public IReadOnlyList<CategorySummary> Categories { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Categories = await _categoryService.GetAllAsync(cancellationToken);
    }

    /// <summary>POST from the row's delete form (after the confirm popup).</summary>
    public async Task<IActionResult> OnPostDeleteAsync(int id, CancellationToken cancellationToken)
    {
        var result = await _categoryService.DeleteAsync(id, cancellationToken);

        switch (result)
        {
            case DeleteResult.Deleted:
                TempData.SetToast(ToastKind.Success, L["Category deleted."]);
                break;
            case DeleteResult.InUse:
                TempData.SetToast(ToastKind.Error, L["This category still has products. Move them to another category first."]);
                break;
            default:
                TempData.SetToast(ToastKind.Error, L["Category not found. It may have been deleted already."]);
                break;
        }

        // Post/Redirect/Get: refreshing the page won't send the delete again.
        return RedirectToPage();
    }
}
