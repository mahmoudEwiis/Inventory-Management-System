using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Pages.Account;

/// <summary>
/// /Account/Login: every other page sends a signed-out user here, with the page
/// they wanted in ReturnUrl, and this page sends them back after signing in.
/// </summary>
[AllowAnonymous]
public class LoginModel : PageModel
{
    private readonly IAuthService _authService;
    private readonly IStringLocalizer<SharedResource> L;

    public LoginModel(IAuthService authService, IStringLocalizer<SharedResource> localizer)
    {
        _authService = authService;
        L = localizer;
    }

    [BindProperty]
    public LoginFormModel Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public IActionResult OnGet()
    {
        // Already signed in: nothing to do here.
        if (User.Identity?.IsAuthenticated == true)
        {
            return LocalRedirect(SafeReturnUrl);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var outcome = await _authService.SignInAsync(Input.Email, Input.Password, Input.RememberMe, cancellationToken);
        if (outcome == SignInOutcome.Succeeded)
        {
            return LocalRedirect(SafeReturnUrl);
        }

        // One message for an unknown email and a wrong password, so the form
        // doesn't tell anyone which emails have an account.
        ModelState.AddModelError(string.Empty, outcome switch
        {
            SignInOutcome.LockedOut => L["Too many failed attempts. Try again in a few minutes."],
            SignInOutcome.Unavailable => L["You can't sign in right now because of a problem on our side. Please try again in a few minutes."],
            _ => L["The email or password is incorrect."]
        });
        return Page();
    }

    /// <summary>Only back to a page of this site, never to an address from outside.</summary>
    private string SafeReturnUrl => Url.IsLocalUrl(ReturnUrl) ? ReturnUrl! : "/Dashboard";
}
