using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Extensions;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryManagement.Web.Pages.Products;

public class CreateModel : PageModel
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public CreateModel(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    [BindProperty]
    public ProductFormModel Product { get; set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await ViewData.LoadCategoryOptionsAsync(_categoryService, cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (Product.NormalizedSku is { } sku
            && await _productService.IsSkuTakenAsync(sku, cancellationToken: cancellationToken))
        {
            ModelState.AddModelError("Product.Sku", $"SKU \"{sku}\" is already used by another product.");
        }

        if (Product.CategoryId is { } categoryId
            && !await _categoryService.ExistsAsync(categoryId, cancellationToken))
        {
            ModelState.AddModelError("Product.CategoryId", "That category no longer exists. Choose another one.");
        }

        if (!ModelState.IsValid)
        {
            // Show the form again with the error messages.
            await ViewData.LoadCategoryOptionsAsync(_categoryService, cancellationToken);
            return Page();
        }

        await _productService.AddAsync(Product.ToEntity(), cancellationToken);
        return RedirectToPage("Index");
    }
}
