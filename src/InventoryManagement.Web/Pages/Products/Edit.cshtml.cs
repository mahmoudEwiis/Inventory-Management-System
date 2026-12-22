using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Extensions;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Pages.Products;

public class EditModel : PageModel
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly ISupplierService _supplierService;
    private readonly IStringLocalizer<SharedResource> L;

    public EditModel(IProductService productService, ICategoryService categoryService, ISupplierService supplierService, IStringLocalizer<SharedResource> localizer)
    {
        L = localizer;
        _productService = productService;
        _categoryService = categoryService;
        _supplierService = supplierService;
    }

    [BindProperty]
    public ProductFormModel Product { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        var product = await _productService.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return NotFound();
        }

        Product = ProductFormModel.FromEntity(product);
        await ViewData.LoadProductFormOptionsAsync(_categoryService, _supplierService, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        // The id in the URL is the one being edited; ignore any other id in the form.
        Product.Id = id;

        // The form only shows the quantity, so it isn't posted.
        if (await _productService.GetByIdAsync(id, cancellationToken) is not { } saved)
        {
            return NotFound();
        }
        Product.Quantity = saved.Quantity;

        if (Product.NormalizedSku is { } sku
            && await _productService.IsSkuTakenAsync(sku, exceptProductId: id, cancellationToken))
        {
            ModelState.AddModelError("Product.Sku", L["SKU \"{0}\" is already used by another product.", sku]);
        }

        // The category or supplier may have been deleted while the form was open.
        await ModelState.CheckProductReferencesAsync(Product, _categoryService, _supplierService, L, cancellationToken);

        if (!ModelState.IsValid)
        {
            // Unlike BookListRazor's Edit (which redirected and lost the input),
            // show the form again with what the user typed and the errors.
            await ViewData.LoadProductFormOptionsAsync(_categoryService, _supplierService, cancellationToken);
            return Page();
        }

        var updated = await _productService.UpdateAsync(Product.ToEntity(), cancellationToken);
        if (!updated)
        {
            // Deleted by someone else while this form was open.
            return NotFound();
        }

        return RedirectToPage("Index");
    }
}
