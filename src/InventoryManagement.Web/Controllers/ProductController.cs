using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;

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

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>GET api/product → { "data": [ ...products ] }, the shape DataTables reads by default.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllAsync(cancellationToken);
        var data = products.Select(ProductListItem.FromEntity);
        return Ok(new { data });
    }

    /// <summary>DELETE api/product/5 → { success, message } for the toast message.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _productService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound(new { success = false, message = "Product not found. It may have been deleted already." });
        }

        return Ok(new { success = true, message = "Product deleted." });
    }
}
