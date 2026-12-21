using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using InventoryManagement.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryManagement.Web.Pages.Suppliers;

public class IndexModel : PageModel
{
    private readonly ISupplierService _supplierService;

    public IndexModel(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    public IReadOnlyList<SupplierSummary> Suppliers { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Suppliers = await _supplierService.GetAllAsync(cancellationToken);
    }

    /// <summary>POST from the row's delete form (after the confirm popup).</summary>
    public async Task<IActionResult> OnPostDeleteAsync(int id, CancellationToken cancellationToken)
    {
        var result = await _supplierService.DeleteAsync(id, cancellationToken);

        switch (result)
        {
            case DeleteResult.Deleted:
                TempData.SetToast(ToastKind.Success, "Supplier deleted.");
                break;
            case DeleteResult.InUse:
                TempData.SetToast(ToastKind.Error, "This supplier still has products. Move them to another supplier first.");
                break;
            default:
                TempData.SetToast(ToastKind.Error, "Supplier not found. It may have been deleted already.");
                break;
        }

        // Post/Redirect/Get: refreshing the page won't send the delete again.
        return RedirectToPage();
    }
}
