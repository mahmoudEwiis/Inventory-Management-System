using System.ComponentModel.DataAnnotations;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Web.Localization;

namespace InventoryManagement.Web.Models;

/// <summary>What the supplier form posts, with its validation rules.</summary>
public class SupplierFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = ValidationMessages.Required)]
    [StringLength(200, ErrorMessage = ValidationMessages.MaxLength)]
    [Display(Name = "Supplier name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = ValidationMessages.MaxLength)]
    [Display(Name = "Contact person")]
    public string? ContactName { get; set; }

    [EmailAddress(ErrorMessage = ValidationMessages.Email)]
    [StringLength(200, ErrorMessage = ValidationMessages.MaxLength)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Phone(ErrorMessage = ValidationMessages.Phone)]
    [StringLength(30, ErrorMessage = ValidationMessages.MaxLength)]
    [Display(Name = "Phone")]
    public string? Phone { get; set; }

    public string TrimmedName => Name.Trim();

    public Supplier ToEntity() => new()
    {
        Id = Id,
        Name = TrimmedName,
        ContactName = Clean(ContactName),
        Email = Clean(Email),
        Phone = Clean(Phone)
    };

    public static SupplierFormModel FromEntity(Supplier supplier) => new()
    {
        Id = supplier.Id,
        Name = supplier.Name,
        ContactName = supplier.ContactName,
        Email = supplier.Email,
        Phone = supplier.Phone
    };

    /// <summary>Trimmed, or null when left empty.</summary>
    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
