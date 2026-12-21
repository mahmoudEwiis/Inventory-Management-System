using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Enums;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryManagement.Web.Pages.Products;

/// <summary>
/// The table itself is filled by DataTables from GET api/product (see products.js).
/// The page only renders the first numbers on the cards and tabs, so they show
/// before the AJAX call returns; products.js keeps them up to date afterwards.
/// </summary>
public class IndexModel : PageModel
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public IndexModel(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    public int TotalCount { get; private set; }
    public int InStockCount { get; private set; }
    public int LowStockCount { get; private set; }
    public int OutOfStockCount { get; private set; }
    public int CategoryCount { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllAsync(cancellationToken);

        TotalCount = products.Count;
        InStockCount = products.Count(p => p.Status == StockStatus.InStock);
        LowStockCount = products.Count(p => p.Status == StockStatus.LowStock);
        OutOfStockCount = products.Count(p => p.Status == StockStatus.OutOfStock);
        CategoryCount = (await _categoryService.GetAllAsync(cancellationToken)).Count;
    }
}
