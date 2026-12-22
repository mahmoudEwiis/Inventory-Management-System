using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Web.Extensions;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Pages.Stock;

/// <summary>/Stock/Adjust/5: change product 5's quantity, and see its latest movements.</summary>
public class AdjustModel : PageModel
{
    private const int RecentCount = 10;

    private readonly IStockService _stockService;
    private readonly IProductService _productService;
    private readonly IStringLocalizer<SharedResource> L;

    public AdjustModel(IStockService stockService, IProductService productService, IStringLocalizer<SharedResource> localizer)
    {
        _stockService = stockService;
        _productService = productService;
        L = localizer;
    }

    [BindProperty]
    public StockFormModel Form { get; set; } = new();

    public Product Product { get; private set; } = null!;

    public StockHistoryPage Recent { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken) =>
        await ShowAsync(id, cancellationToken);

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        if (Form.Reason is { } picked && !picked.CanBePicked())
        {
            ModelState.AddModelError("Form.Reason", L["Choose a reason."]);
        }

        if (Form.Quantity == 0 && Form.Reason != StockReason.Count)
        {
            ModelState.AddModelError("Form.Quantity", L["Enter at least 1."]);
        }

        if (!ModelState.IsValid)
        {
            return await ShowAsync(id, cancellationToken);
        }

        var result = await _stockService.AdjustAsync(
            new StockAdjustment(id, Form.Reason!.Value, Form.Quantity!.Value, Form.ExpectedQuantity, Clean(Form.Reference), Clean(Form.Note)),
            cancellationToken);

        switch (result.Status)
        {
            case StockChangeStatus.Done:
                TempData.SetToast(ToastKind.Success, L["Stock updated. Quantity is now {0}.", result.Quantity]);
                return RedirectToPage(new { id });
            case StockChangeStatus.NotFound:
                return NotFound();
            case StockChangeStatus.NotEnoughStock:
                ModelState.AddModelError("Form.Quantity", L["Only {0} in stock.", result.Quantity]);
                break;
            case StockChangeStatus.TooMuchStock:
                ModelState.AddModelError("Form.Quantity", L["The quantity can't go over 1,000,000."]);
                break;
            case StockChangeStatus.QuantityChanged:
                ModelState.AddModelError("Form.Quantity", L["The stock changed to {0} while you were counting. Check your count, then save again.", result.Quantity]);
                break;
        }

        return await ShowAsync(id, cancellationToken);
    }

    private async Task<IActionResult> ShowAsync(int id, CancellationToken cancellationToken)
    {
        if (await _productService.GetByIdAsync(id, cancellationToken) is not { } product)
        {
            return NotFound();
        }

        Product = product;
        Recent = await _stockService.GetHistoryAsync(
            new StockHistoryFilter(null, null, null, id, []), page: 1, RecentCount, cancellationToken);

        // The hidden field always holds the quantity on screen, not the one posted before.
        Form.ExpectedQuantity = product.Quantity;
        ModelState.Remove("Form.ExpectedQuantity");
        return Page();
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
