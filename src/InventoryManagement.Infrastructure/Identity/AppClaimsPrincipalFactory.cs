using System.Security.Claims;
using InventoryManagement.Application.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace InventoryManagement.Infrastructure.Identity;

/// <summary>
/// Adds the display name to the sign-in cookie, so the top bar can show it
/// without reading the database on every page.
/// </summary>
public class AppClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
{
    public AppClaimsPrincipalFactory(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<IdentityOptions> options)
        : base(userManager, roleManager, options)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim(AppClaimTypes.DisplayName, user.DisplayName));
        return identity;
    }
}
