using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Pages.Account;

/// <summary>
/// POST /Account/Logout from the sidebar's Sign out button. Only POST signs out
/// (with the anti-forgery token), so a link on another site can't sign anyone out.
/// </summary>
public class LogoutModel : PageModel
{
    private readonly IAuthService _authService;
    private readonly IStringLocalizer<SharedResource> L;

    public LogoutModel(IAuthService authService, IStringLocalizer<SharedResource> localizer)
    {
        _authService = authService;
        L = localizer;
    }

    public IActionResult OnGet() => RedirectToPage("/Dashboard/Index");

    public async Task<IActionResult> OnPostAsync()
    {
        await _authService.SignOutAsync();
        TempData.SetToast(ToastKind.Success, L["You have signed out."]);
        return RedirectToPage("/Account/Login");
    }
}
