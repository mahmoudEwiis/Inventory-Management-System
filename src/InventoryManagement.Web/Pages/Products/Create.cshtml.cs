using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryManagement.Web.Pages.Products;

public class CreateModel : PageModel
{
    private readonly IProductService _productService;

    public CreateModel(IProductService productService)
    {
        _productService = productService;
    }

    [BindProperty]
    public ProductFormModel Product { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (Product.NormalizedSku is { } sku
            && await _productService.IsSkuTakenAsync(sku, cancellationToken: cancellationToken))
        {
            ModelState.AddModelError("Product.Sku", $"SKU \"{sku}\" is already used by another product.");
        }

        if (!ModelState.IsValid)
        {
            // Show the form again with the error messages.
            return Page();
        }

        await _productService.AddAsync(Product.ToEntity(), cancellationToken);
        return RedirectToPage("Index");
    }
}
