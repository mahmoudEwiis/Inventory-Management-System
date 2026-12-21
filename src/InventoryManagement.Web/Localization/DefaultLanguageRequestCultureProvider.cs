using InventoryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Localization;

namespace InventoryManagement.Web.Localization;

/// <summary>
/// For a visitor without the language cookie: the default language chosen on
/// the Settings page (stored in the database, cached by ISettingsService).
/// </summary>
public class DefaultLanguageRequestCultureProvider : RequestCultureProvider
{
    public override async Task<ProviderCultureResult?> DetermineProviderCultureResult(HttpContext httpContext)
    {
        try
        {
            var settings = httpContext.RequestServices.GetRequiredService<ISettingsService>();
            var language = await settings.GetDefaultLanguageAsync(httpContext.RequestAborted);

            return AppLanguages.All.Contains(language)
                ? new ProviderCultureResult(AppLanguages.FormatCulture, language)
                : NullProviderCultureResult.Result;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Without the database the site still opens (in English), so the
            // error page can be shown instead of failing here as well.
            httpContext.RequestServices.GetRequiredService<ILogger<DefaultLanguageRequestCultureProvider>>()
                .LogWarning(ex, "Could not read the default language; using English.");
            return NullProviderCultureResult.Result;
        }
    }
}
