using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryManagement.Web.Pages.Products;

public class IndexModel : PageModel
{
    private readonly IProductService _productService;

    public IndexModel(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>Selected tab, from the query string: ?status=LowStock. Null = all products.</summary>
    [BindProperty(SupportsGet = true)]
    public StockStatus? Status { get; set; }

    /// <summary>Products shown in the table (after the tab filter).</summary>
    public IReadOnlyList<Product> Products { get; private set; } = [];

    // Numbers for the cards and the tab labels, always over ALL products.
    public int TotalCount { get; private set; }
    public int InStockCount { get; private set; }
    public int LowStockCount { get; private set; }
    public int OutOfStockCount { get; private set; }
    public int CategoryCount { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var allProducts = await _productService.GetAllAsync(cancellationToken);

        TotalCount = allProducts.Count;
        InStockCount = allProducts.Count(p => p.Status == StockStatus.InStock);
        LowStockCount = allProducts.Count(p => p.Status == StockStatus.LowStock);
        OutOfStockCount = allProducts.Count(p => p.Status == StockStatus.OutOfStock);
        CategoryCount = allProducts
            .Select(p => p.Category.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

        Products = Status is null
            ? allProducts
            : allProducts.Where(p => p.Status == Status).ToList();
    }
}
