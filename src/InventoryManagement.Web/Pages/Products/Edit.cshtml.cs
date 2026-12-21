using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryManagement.Web.Pages.Products;

public class EditModel : PageModel
{
    private readonly IProductService _productService;

    public EditModel(IProductService productService)
    {
        _productService = productService;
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
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        // The id in the URL is the one being edited; ignore any other id in the form.
        Product.Id = id;

        if (Product.NormalizedSku is { } sku
            && await _productService.IsSkuTakenAsync(sku, exceptProductId: id, cancellationToken))
        {
            ModelState.AddModelError("Product.Sku", $"SKU \"{sku}\" is already used by another product.");
        }

        if (!ModelState.IsValid)
        {
            // Unlike BookListRazor's Edit (which redirected and lost the input),
            // show the form again with what the user typed and the errors.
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
