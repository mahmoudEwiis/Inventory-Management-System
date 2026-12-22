using System.ComponentModel.DataAnnotations;
using System.Globalization;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Exports;
using InventoryManagement.Web.Extensions;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Controllers;

/// <summary>
/// JSON API for the product table (DataTables loads and deletes through it).
/// Same idea as BookController in BookListRazor, but it goes through
/// IProductService instead of the DbContext.
/// </summary>
[Route("api/product")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IStringLocalizer<SharedResource> L;

    public ProductController(IProductService productService, ICategoryService categoryService, IStringLocalizer<SharedResource> localizer)
    {
        _productService = productService;
        _categoryService = categoryService;
        L = localizer;
    }

    /// <summary>GET api/product → { "data": [ ...products ] }, the shape DataTables reads by default.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllAsync(cancellationToken);
        var data = products.Select(p => ProductListItem.FromEntity(p, L));
        return Ok(new { data });
    }

    /// <summary>
    /// GET api/product/export → a CSV file of the products. The Export button sends the
    /// table's status tab, search and sort, so the file matches what's on screen;
    /// with no parameters it holds every product. Column titles and labels are in the
    /// request's language; numbers are plain (2.99) so a spreadsheet can add them up.
    /// </summary>
    /// <param name="status">InStock, LowStock or OutOfStock; anything else means all.</param>
    /// <param name="sort">One of <see cref="ProductTableFilter.SortKeys"/>; the default is the name.</param>
    /// <param name="dir">"desc" for descending; anything else is ascending.</param>
    [HttpGet("export")]
    public async Task<IActionResult> Export(
        string? status, string? search, string? sort, string? dir, CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllAsync(cancellationToken);
        var rows = ProductTableFilter.Apply(products, status, search, sort, dir == "desc", L);

        string Number(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

        var csv = CsvFile.Build(
            [
                L["Product name"], L["SKU"], L["Category"], L["Supplier"],
                L["Quantity in stock"], L["Minimum stock"], L["Sold by"],
                L["Price"], L["Stock value"], L["Status"]
            ],
            rows.Select(p => new[]
            {
                CsvFile.Text(p.Name),
                CsvFile.Text(p.Sku),
                CsvFile.Text(p.Category.Name),
                CsvFile.Text(p.Supplier.Name),
                CsvFile.Value(p.Quantity.ToString(CultureInfo.InvariantCulture)),
                CsvFile.Value(p.MinStock.ToString(CultureInfo.InvariantCulture)),
                CsvFile.Value(p.Unit.UnitLabel(L)),
                CsvFile.Value(Number(p.Price)),
                CsvFile.Value(Number(p.Quantity * p.Price)),
                CsvFile.Value(p.Status.StatusLabel(L))
            }));

        return File(csv, "text/csv; charset=utf-8", $"products-{DateTime.Now:yyyy-MM-dd}.csv");
    }

    /// <summary>
    /// GET api/product/sku?categoryId=4&amp;name=Chicken%20Breast → { "sku": "MEA-BRE-001" },
    /// a free code for the product form.
    /// </summary>
    /// <param name="productId">The product being edited, if any.</param>
    [HttpGet("sku")]
    public async Task<IActionResult> SuggestSku(
        int categoryId, [StringLength(200)] string name, int? productId, CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetByIdAsync(categoryId, cancellationToken);
        if (category is null)
        {
            return NotFound(new { success = false, message = L["That category no longer exists. Choose another one."].Value });
        }

        var sku = await _productService.SuggestSkuAsync(category.Name, name, productId, cancellationToken);
        return Ok(new { sku });
    }

    /// <summary>DELETE api/product/5 → { success, message } for the toast message.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _productService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound(new { success = false, message = L["Product not found. It may have been deleted already."].Value });
        }

        return Ok(new { success = true, message = L["Product deleted."].Value });
    }
}
