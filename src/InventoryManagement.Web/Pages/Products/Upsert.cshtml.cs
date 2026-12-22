using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Extensions;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Pages.Products;

/// <summary>
/// Create and Edit in one page ("update or insert"), like Upsert in BookListRazor:
///   /Products/Upsert      → empty form, saving adds a new product
///   /Products/Upsert/5    → product 5's form, saving updates it
/// </summary>
public class UpsertModel : PageModel
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly ISupplierService _supplierService;
    private readonly IStringLocalizer<SharedResource> L;

    public UpsertModel(IProductService productService, ICategoryService categoryService, ISupplierService supplierService, IStringLocalizer<SharedResource> localizer)
    {
        L = localizer;
        _productService = productService;
        _categoryService = categoryService;
        _supplierService = supplierService;
    }

    [BindProperty]
    public ProductFormModel Product { get; set; } = new();

    /// <summary>No id = adding a new product.</summary>
    public bool IsNew => Product.Id == 0;

    public async Task<IActionResult> OnGetAsync(int? id, CancellationToken cancellationToken)
    {
        if (id is not null)
        {
            var product = await _productService.GetByIdAsync(id.Value, cancellationToken);
            if (product is null)
            {
                return NotFound();
            }

            Product = ProductFormModel.FromEntity(product);
        }

        await ViewData.LoadProductFormOptionsAsync(_categoryService, _supplierService, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id, CancellationToken cancellationToken)
    {
        // The URL decides add vs. edit, never the hidden field in the form.
        Product.Id = id ?? 0;

        // When editing, the form only shows the quantity, so it isn't posted.
        if (!IsNew)
        {
            if (await _productService.GetByIdAsync(Product.Id, cancellationToken) is not { } saved)
            {
                return NotFound();
            }
            Product.Quantity = saved.Quantity;
        }

        if (Product.NormalizedSku is { } sku
            && await _productService.IsSkuTakenAsync(sku, exceptProductId: IsNew ? null : Product.Id, cancellationToken))
        {
            ModelState.AddModelError("Product.Sku", L["SKU \"{0}\" is already used by another product.", sku]);
        }

        // The category or supplier may have been deleted while the form was open.
        await ModelState.CheckProductReferencesAsync(Product, _categoryService, _supplierService, L, cancellationToken);

        if (!ModelState.IsValid)
        {
            await ViewData.LoadProductFormOptionsAsync(_categoryService, _supplierService, cancellationToken);
            return Page();
        }

        if (IsNew)
        {
            await _productService.AddAsync(Product.ToEntity(), cancellationToken);
        }
        else
        {
            var updated = await _productService.UpdateAsync(Product.ToEntity(), cancellationToken);
            if (!updated)
            {
                return NotFound();
            }
        }

        return RedirectToPage("Index");
    }
}
