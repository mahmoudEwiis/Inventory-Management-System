using Microsoft.AspNetCore.Identity;

namespace InventoryManagement.Infrastructure.Identity;

/// <summary>
/// A person who can sign in. Kept in Infrastructure: it's ASP.NET Core Identity's
/// type, not part of the inventory Domain.
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>Shown in the top bar, e.g. "Admin User".</summary>
    public string DisplayName { get; set; } = string.Empty;
}
