using System.ComponentModel.DataAnnotations;
using InventoryManagement.Web.Localization;

namespace InventoryManagement.Web.Models;

/// <summary>What the sign-in form posts.</summary>
public class LoginFormModel
{
    [Required(ErrorMessage = ValidationMessages.Required)]
    [EmailAddress(ErrorMessage = ValidationMessages.Email)]
    [StringLength(256, ErrorMessage = ValidationMessages.MaxLength)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = ValidationMessages.Required)]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Keep me signed in")]
    public bool RememberMe { get; set; }
}
