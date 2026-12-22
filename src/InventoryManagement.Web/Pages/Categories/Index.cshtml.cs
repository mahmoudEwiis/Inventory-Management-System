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

    // Values of the ?show= filter.
    public const string Used = "used";
    public const string Empty = "empty";

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Show { get; set; }

    /// <summary>Every category, for the tab counts.</summary>
    public IReadOnlyList<CategorySummary> All { get; private set; } = [];

    /// <summary>The ones that match the filter.</summary>
    public IReadOnlyList<CategorySummary> Categories { get; private set; } = [];

    public bool IsFiltered => Show is not null || !string.IsNullOrWhiteSpace(Search);

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        // An unknown value shows everything.
        Show = Show is Used or Empty ? Show : null;

        All = await _categoryService.GetAllAsync(cancellationToken);

        // The list is short and already loaded for the counts, so it's filtered here.
        var rows = All.Where(c => TextSearch.Matches(Search, c.Name, c.Description));
        rows = Show switch
        {
            Used => rows.Where(c => c.ProductCount > 0),
            Empty => rows.Where(c => c.ProductCount == 0),
            _ => rows
        };
        Categories = rows.ToList();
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
        // The filter stays as it was.
        return RedirectToPage(new { Search, Show });
    }
}
