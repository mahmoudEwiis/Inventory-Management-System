using InventoryManagement.Web.Localization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryManagement.Web.Pages;

/// <summary>
/// POST /Language from the topbar's language button: remembers the language in a
/// cookie for a year, then goes back to the page the user was on.
/// </summary>
// Also before signing in (the login page has the language button).
[AllowAnonymous]
public class LanguageModel : PageModel
{
    public IActionResult OnGet() => RedirectToPage("/Index");

    public IActionResult OnPost(string language, string? returnUrl)
    {
        if (!AppLanguages.All.Contains(language))
        {
            return BadRequest();
        }

        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            AppLanguages.CookieValue(language),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true, // a preference the user asked for, not tracking
                SameSite = SameSiteMode.Lax,
                HttpOnly = true
            });

        // Only back to a page of this site, never to an address from outside.
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/");
    }
}
