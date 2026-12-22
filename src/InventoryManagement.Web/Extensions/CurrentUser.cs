using System.Security.Claims;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;

namespace InventoryManagement.Web.Extensions;

/// <summary>The signed-in user, read from the sign-in cookie.</summary>
public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    // Every page needs a signed-in user, so "System" is only for code outside a request.
    public string Name =>
        _httpContextAccessor.HttpContext?.User is { Identity.IsAuthenticated: true } user
            ? user.FindFirstValue(AppClaimTypes.DisplayName) is { Length: > 0 } name ? name : user.Identity.Name ?? "System"
            : "System";
}
