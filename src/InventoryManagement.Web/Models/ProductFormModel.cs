using System.ComponentModel.DataAnnotations;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Web.Localization;

namespace InventoryManagement.Web.Models;

/// <summary>
/// What the product form posts. The validation rules live here, not on the
/// Domain entity, so Domain stays free of UI concerns. The same model will be
/// reused by the Edit and Upsert pages.
/// </summary>
public class ProductFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = ValidationMessages.Required)]
    [StringLength(200, ErrorMessage = ValidationMessages.MaxLength)]
    [Display(Name = "Product name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = ValidationMessages.MaxLength)]
    [RegularExpression("^[A-Za-z0-9-]+$", ErrorMessage = "SKU can only contain letters, numbers and dashes.")]
    [Display(Name = "SKU")]
    public string? Sku { get; set; }

    // Nullable so "Choose a category…" (an empty value) gives this message instead of
    // "The value '' is invalid". The page also checks that the category exists.
    [Required(ErrorMessage = "Choose a category.")]
    [Display(Name = "Category")]
    public int? CategoryId { get; set; }

    // Nullable for the same reason as CategoryId.
    [Required(ErrorMessage = "Choose a supplier.")]
    [Display(Name = "Supplier")]
    public int? SupplierId { get; set; }

    // Only for a new product. Afterwards the quantity changes through Adjust Stock, and
    // the form just shows it.
    // An explicit [Required]: the one MVC adds by itself for an int has an untranslated message.
    [Required(ErrorMessage = ValidationMessages.Required)]
    [Range(0, 1_000_000, ErrorMessage = ValidationMessages.Range)]
    [Display(Name = "Quantity in stock")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = ValidationMessages.Required)]
    [Range(0, 1_000_000, ErrorMessage = ValidationMessages.Range)]
    [Display(Name = "Minimum stock")]
    public int MinStock { get; set; }

    [Required(ErrorMessage = ValidationMessages.Required)]
    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Price must be between 0.01 and 1,000,000.")]
    [Display(Name = "Price")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = ValidationMessages.Required)]
    [Display(Name = "Sold by")]
    public ProductUnit Unit { get; set; } = ProductUnit.Piece;

    [Url(ErrorMessage = ValidationMessages.Url)]
    [StringLength(500, ErrorMessage = ValidationMessages.MaxLength)]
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
        // Only called after validation passed, so it has a value.
        CategoryId = CategoryId!.Value,
        SupplierId = SupplierId!.Value,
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
        CategoryId = product.CategoryId,
        SupplierId = product.SupplierId,
        Quantity = product.Quantity,
        MinStock = product.MinStock,
        Price = product.Price,
        Unit = product.Unit,
        ImageUrl = product.ImageUrl
    };
}
