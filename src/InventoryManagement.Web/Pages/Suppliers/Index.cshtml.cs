using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using InventoryManagement.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Pages.Suppliers;

public class IndexModel : PageModel
{
    private readonly ISupplierService _supplierService;
    private readonly IStringLocalizer<SharedResource> L;

    public IndexModel(ISupplierService supplierService, IStringLocalizer<SharedResource> localizer)
    {
        L = localizer;
        _supplierService = supplierService;
    }

    // Values of the ?show= filter.
    public const string Used = "used";
    public const string Empty = "empty";
    public const string NoContact = "no-contact";

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Show { get; set; }

    /// <summary>Every supplier, for the tab counts.</summary>
    public IReadOnlyList<SupplierSummary> All { get; private set; } = [];

    /// <summary>The ones that match the filter.</summary>
    public IReadOnlyList<SupplierSummary> Suppliers { get; private set; } = [];

    public bool IsFiltered => Show is not null || !string.IsNullOrWhiteSpace(Search);

    public static bool HasNoContact(SupplierSummary s) =>
        s.ContactName is null && s.Email is null && s.Phone is null;

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        // An unknown value shows everything.
        Show = Show is Used or Empty or NoContact ? Show : null;

        All = await _supplierService.GetAllAsync(cancellationToken);

        // The list is short and already loaded for the counts, so it's filtered here.
        var rows = All.Where(s => TextSearch.Matches(Search, s.Name, s.ContactName, s.Email, s.Phone));
        rows = Show switch
        {
            Used => rows.Where(s => s.ProductCount > 0),
            Empty => rows.Where(s => s.ProductCount == 0),
            NoContact => rows.Where(HasNoContact),
            _ => rows
        };
        Suppliers = rows.ToList();
    }

    /// <summary>POST from the row's delete form (after the confirm popup).</summary>
    public async Task<IActionResult> OnPostDeleteAsync(int id, CancellationToken cancellationToken)
    {
        var result = await _supplierService.DeleteAsync(id, cancellationToken);

        switch (result)
        {
            case DeleteResult.Deleted:
                TempData.SetToast(ToastKind.Success, L["Supplier deleted."]);
                break;
            case DeleteResult.InUse:
                TempData.SetToast(ToastKind.Error, L["This supplier still has products. Move them to another supplier first."]);
                break;
            default:
                TempData.SetToast(ToastKind.Error, L["Supplier not found. It may have been deleted already."]);
                break;
        }

        // Post/Redirect/Get: refreshing the page won't send the delete again.
        // The filter stays as it was.
        return RedirectToPage(new { Search, Show });
    }
}
