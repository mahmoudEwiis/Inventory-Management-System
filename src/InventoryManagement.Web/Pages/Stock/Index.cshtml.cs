using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Web.Extensions;
using InventoryManagement.Web.Localization;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Pages.Stock;

/// <summary>Stock History: every movement of every product, newest first.</summary>
public class IndexModel : PageModel
{
    private const int PageSize = 25;

    private readonly IStockService _stockService;
    private readonly IProductService _productService;
    private readonly AppTimeZone _timeZone;
    private readonly IStringLocalizer<SharedResource> L;

    public IndexModel(IStockService stockService, IProductService productService, AppTimeZone timeZone, IStringLocalizer<SharedResource> localizer)
    {
        _stockService = stockService;
        _productService = productService;
        _timeZone = timeZone;
        L = localizer;
    }

    public StockHistoryQuery Filter { get; private set; } = new();

    public StockHistoryPage History { get; private set; } = null!;

    /// <summary>The product the history is limited to, if any.</summary>
    public Product? Product { get; private set; }

    public int FirstRow => History.TotalCount == 0 ? 0 : (History.Page - 1) * PageSize + 1;
    public int LastRow => FirstRow == 0 ? 0 : FirstRow + History.Rows.Count - 1;

    /// <param name="p">Page number ("page" is taken by Razor Pages' own routing).</param>
    public async Task OnGetAsync([FromQuery] StockHistoryQuery filter, int p = 1, CancellationToken cancellationToken = default)
    {
        Filter = filter;

        if (filter.Product is { } productId)
        {
            Product = await _productService.GetByIdAsync(productId, cancellationToken);
            // Deleted, or an old link: show everything.
            filter.Product = Product?.Id;
        }

        History = await _stockService.GetHistoryAsync(filter.ToFilter(_timeZone), p, PageSize, cancellationToken);
    }

    /// <summary>The Reverse button, here and on a product's page (after the confirm popup).</summary>
    public async Task<IActionResult> OnPostReverseAsync(int id, string? returnUrl, CancellationToken cancellationToken)
    {
        var result = await _stockService.ReverseAsync(id, cancellationToken);

        switch (result.Status)
        {
            case StockChangeStatus.Done:
                TempData.SetToast(ToastKind.Success, L["Movement reversed. Quantity is now {0}.", result.Quantity]);
                break;
            case StockChangeStatus.NotEnoughStock:
                TempData.SetToast(ToastKind.Error, L["Can't reverse it: only {0} left in stock.", result.Quantity]);
                break;
            case StockChangeStatus.TooMuchStock:
                TempData.SetToast(ToastKind.Error, L["The quantity can't go over 1,000,000."]);
                break;
            case StockChangeStatus.CannotReverse:
                TempData.SetToast(ToastKind.Error, L["This movement was already reversed."]);
                break;
            default:
                TempData.SetToast(ToastKind.Error, L["Movement not found. Its product may have been deleted."]);
                break;
        }

        // Back to where the button was, but never to another site.
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToPage();
    }
}
