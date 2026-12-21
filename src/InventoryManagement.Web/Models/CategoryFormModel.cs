using System.ComponentModel.DataAnnotations;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Web.Localization;

namespace InventoryManagement.Web.Models;

/// <summary>What the category form posts, with its validation rules.</summary>
public class CategoryFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = ValidationMessages.Required)]
    [StringLength(100, ErrorMessage = ValidationMessages.MaxLength)]
    [Display(Name = "Category name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = ValidationMessages.MaxLength)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    public string TrimmedName => Name.Trim();

    public Category ToEntity() => new()
    {
        Id = Id,
        Name = TrimmedName,
        Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim()
    };

    public static CategoryFormModel FromEntity(Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Description = category.Description
    };
}
