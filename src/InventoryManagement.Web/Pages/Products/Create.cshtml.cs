using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Extensions;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Pages.Products;

public class CreateModel : PageModel
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly ISupplierService _supplierService;
    private readonly IStringLocalizer<SharedResource> L;

    public CreateModel(IProductService productService, ICategoryService categoryService, ISupplierService supplierService, IStringLocalizer<SharedResource> localizer)
    {
        L = localizer;
        _productService = productService;
        _categoryService = categoryService;
        _supplierService = supplierService;
    }

    [BindProperty]
    public ProductFormModel Product { get; set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await ViewData.LoadProductFormOptionsAsync(_categoryService, _supplierService, cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (Product.NormalizedSku is { } sku
            && await _productService.IsSkuTakenAsync(sku, cancellationToken: cancellationToken))
        {
            ModelState.AddModelError("Product.Sku", L["SKU \"{0}\" is already used by another product.", sku]);
        }

        // The category or supplier may have been deleted while the form was open.
        await ModelState.CheckProductReferencesAsync(Product, _categoryService, _supplierService, L, cancellationToken);

        if (!ModelState.IsValid)
        {
            // Show the form again with the error messages.
            await ViewData.LoadProductFormOptionsAsync(_categoryService, _supplierService, cancellationToken);
            return Page();
        }

        await _productService.AddAsync(Product.ToEntity(), cancellationToken);
        return RedirectToPage("Index");
    }
}
