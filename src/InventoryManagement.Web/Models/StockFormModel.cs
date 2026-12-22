using System.ComponentModel.DataAnnotations;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Web.Localization;

namespace InventoryManagement.Web.Models;

/// <summary>What the Adjust Stock form posts, with its validation rules.</summary>
public class StockFormModel
{
    // Nullable so "Choose a reason…" (an empty value) gives this message.
    [Required(ErrorMessage = "Choose a reason.")]
    [Display(Name = "Reason")]
    public StockReason? Reason { get; set; }

    // Nullable so the box starts empty. The page also refuses 0, except for a count.
    [Required(ErrorMessage = ValidationMessages.Required)]
    [Range(0, 1_000_000, ErrorMessage = ValidationMessages.Range)]
    [Display(Name = "Quantity")]
    public int? Quantity { get; set; }

    /// <summary>The stock shown when the form opened (hidden field).</summary>
    public int ExpectedQuantity { get; set; }

    [StringLength(100, ErrorMessage = ValidationMessages.MaxLength)]
    [Display(Name = "Reference")]
    public string? Reference { get; set; }

    [StringLength(300, ErrorMessage = ValidationMessages.MaxLength)]
    [Display(Name = "Note")]
    public string? Note { get; set; }
}
