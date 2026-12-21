using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Extensions;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Pages.Suppliers;

/// <summary>
///   /Suppliers/Upsert      → add a supplier
///   /Suppliers/Upsert/5    → edit supplier 5
/// </summary>
public class UpsertModel : PageModel
{
    private readonly ISupplierService _supplierService;
    private readonly IStringLocalizer<SharedResource> L;

    public UpsertModel(ISupplierService supplierService, IStringLocalizer<SharedResource> localizer)
    {
        L = localizer;
        _supplierService = supplierService;
    }

    [BindProperty]
    public SupplierFormModel Supplier { get; set; } = new();

    public bool IsNew => Supplier.Id == 0;

    public async Task<IActionResult> OnGetAsync(int? id, CancellationToken cancellationToken)
    {
        if (id is null)
        {
            return Page();
        }

        var supplier = await _supplierService.GetByIdAsync(id.Value, cancellationToken);
        if (supplier is null)
        {
            return NotFound();
        }

        Supplier = SupplierFormModel.FromEntity(supplier);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id, CancellationToken cancellationToken)
    {
        // The URL decides add vs. edit, never the hidden field in the form.
        Supplier.Id = id ?? 0;

        if (!string.IsNullOrWhiteSpace(Supplier.Name)
            && await _supplierService.IsNameTakenAsync(Supplier.TrimmedName, IsNew ? null : Supplier.Id, cancellationToken))
        {
            ModelState.AddModelError("Supplier.Name", L["A supplier named \"{0}\" already exists.", Supplier.TrimmedName]);
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (IsNew)
        {
            await _supplierService.AddAsync(Supplier.ToEntity(), cancellationToken);
            TempData.SetToast(ToastKind.Success, L["Supplier added."]);
        }
        else
        {
            if (!await _supplierService.UpdateAsync(Supplier.ToEntity(), cancellationToken))
            {
                return NotFound();
            }
            TempData.SetToast(ToastKind.Success, L["Supplier saved."]);
        }

        return RedirectToPage("Index");
    }
}
