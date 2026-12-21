using System.Globalization;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Extensions;
using InventoryManagement.Web.Localization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Pages.Settings;

public class IndexModel : PageModel
{
    private readonly ISettingsService _settingsService;
    private readonly IStringLocalizer<SharedResource> L;

    public IndexModel(ISettingsService settingsService, IStringLocalizer<SharedResource> localizer)
    {
        _settingsService = settingsService;
        L = localizer;
    }

    /// <summary>"en" or "ar".</summary>
    [BindProperty]
    public string DefaultLanguage { get; set; } = AppLanguages.English;

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        DefaultLanguage = await _settingsService.GetDefaultLanguageAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!AppLanguages.All.Contains(DefaultLanguage))
        {
            ModelState.AddModelError(nameof(DefaultLanguage), L["Choose a language."]);
            return Page();
        }

        await _settingsService.SetDefaultLanguageAsync(DefaultLanguage, cancellationToken);

        // This browser follows the new default from now on, so the change shows
        // right away. The language button can still pick another one.
        Response.Cookies.Delete(CookieRequestCultureProvider.DefaultCookieName);

        // The next page is in the new language, so the message is too.
        CultureInfo.CurrentUICulture = new CultureInfo(DefaultLanguage);
        TempData.SetToast(ToastKind.Success, L["Settings saved."]);

        return RedirectToPage();
    }
}
