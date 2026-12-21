using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Extensions;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Pages.Categories;

/// <summary>
///   /Categories/Upsert      → add a category
///   /Categories/Upsert/5    → edit category 5
/// </summary>
public class UpsertModel : PageModel
{
    private readonly ICategoryService _categoryService;
    private readonly IStringLocalizer<SharedResource> L;

    public UpsertModel(ICategoryService categoryService, IStringLocalizer<SharedResource> localizer)
    {
        L = localizer;
        _categoryService = categoryService;
    }

    [BindProperty]
    public CategoryFormModel Category { get; set; } = new();

    public bool IsNew => Category.Id == 0;

    public async Task<IActionResult> OnGetAsync(int? id, CancellationToken cancellationToken)
    {
        if (id is null)
        {
            return Page();
        }

        var category = await _categoryService.GetByIdAsync(id.Value, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        Category = CategoryFormModel.FromEntity(category);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id, CancellationToken cancellationToken)
    {
        // The URL decides add vs. edit, never the hidden field in the form.
        Category.Id = id ?? 0;

        if (!string.IsNullOrWhiteSpace(Category.Name)
            && await _categoryService.IsNameTakenAsync(Category.TrimmedName, IsNew ? null : Category.Id, cancellationToken))
        {
            ModelState.AddModelError("Category.Name", L["A category named \"{0}\" already exists.", Category.TrimmedName]);
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (IsNew)
        {
            await _categoryService.AddAsync(Category.ToEntity(), cancellationToken);
            TempData.SetToast(ToastKind.Success, L["Category added."]);
        }
        else
        {
            if (!await _categoryService.UpdateAsync(Category.ToEntity(), cancellationToken))
            {
                return NotFound();
            }
            TempData.SetToast(ToastKind.Success, L["Category saved."]);
        }

        return RedirectToPage("Index");
    }
}
