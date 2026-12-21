namespace InventoryManagement.Domain.Entities;

/// <summary>
/// Settings for the whole app, kept in one row of the AppSettings table.
/// </summary>
public class AppSettings
{
    /// <summary>Id of the one settings row.</summary>
    public const int SingleRowId = 1;

    public int Id { get; set; } = SingleRowId;

    /// <summary>
    /// Language code ("en" or "ar") the site opens in for a visitor who hasn't
    /// picked one with the language button.
    /// </summary>
    public string DefaultLanguage { get; set; } = "en";
}
