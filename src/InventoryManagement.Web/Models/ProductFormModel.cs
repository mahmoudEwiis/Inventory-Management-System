using System.ComponentModel.DataAnnotations;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Web.Models;

/// <summary>
/// What the product form posts. The validation rules live here, not on the
/// Domain entity, so Domain stays free of UI concerns. The same model will be
/// reused by the Edit and Upsert pages.
/// </summary>
public class ProductFormModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    [Display(Name = "Product name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(50)]
    [RegularExpression("^[A-Za-z0-9-]+$", ErrorMessage = "SKU can only contain letters, numbers and dashes.")]
    [Display(Name = "SKU")]
    public string? Sku { get; set; }

    [Required]
    [StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Supplier { get; set; } = string.Empty;

    [Range(0, 1_000_000)]
    [Display(Name = "Quantity in stock")]
    public int Quantity { get; set; }

    [Range(0, 1_000_000)]
    [Display(Name = "Minimum stock")]
    public int MinStock { get; set; }

    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Price must be between 0.01 and 1,000,000.")]
    public decimal Price { get; set; }

    [Display(Name = "Sold by")]
    public ProductUnit Unit { get; set; } = ProductUnit.Piece;

    [Url]
    [StringLength(500)]
    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// SKU as stored: trimmed and upper-case, so "frt-ban-001" and "FRT-BAN-001"
    /// count as the same code. Empty means no SKU.
    /// </summary>
    public string? NormalizedSku =>
        string.IsNullOrWhiteSpace(Sku) ? null : Sku.Trim().ToUpperInvariant();

    public Product ToEntity() => new()
    {
        Id = Id,
        Name = Name.Trim(),
        Sku = NormalizedSku,
        Category = Category.Trim(),
        Supplier = Supplier.Trim(),
        Quantity = Quantity,
        MinStock = MinStock,
        Price = Price,
        Unit = Unit,
        ImageUrl = string.IsNullOrWhiteSpace(ImageUrl) ? null : ImageUrl.Trim()
    };

    public static ProductFormModel FromEntity(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Sku = product.Sku,
        Category = product.Category,
        Supplier = product.Supplier,
        Quantity = product.Quantity,
        MinStock = product.MinStock,
        Price = product.Price,
        Unit = product.Unit,
        ImageUrl = product.ImageUrl
    };
}
