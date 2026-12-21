using System.Globalization;
using Microsoft.AspNetCore.Localization;

namespace InventoryManagement.Web.Localization;

/// <summary>The languages the UI can be shown in, and how the choice is stored.</summary>
public static class AppLanguages
{
    public const string English = "en";
    public const string Arabic = "ar";

    public static readonly string[] All = [English, Arabic];

    /// <summary>
    /// Numbers, prices and form input are always parsed and formatted as en-US,
    /// in both languages. Only the texts change. (The "ar" culture formats 2.99 as
    /// "2٫99", which the price input and model binding would not read back.)
    /// </summary>
    public const string FormatCulture = "en-US";

    public static bool IsArabic => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == Arabic;

    /// <summary>The language cookie's value for the given UI language.</summary>
    public static string CookieValue(string language) =>
        CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(FormatCulture, language));
}
