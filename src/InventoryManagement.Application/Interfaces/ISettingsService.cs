namespace InventoryManagement.Application.Interfaces;

public interface ISettingsService
{
    /// <summary>
    /// The language code for visitors who haven't picked one. Read on every
    /// request, so implementations should cache it.
    /// </summary>
    Task<string> GetDefaultLanguageAsync(CancellationToken cancellationToken = default);

    Task SetDefaultLanguageAsync(string language, CancellationToken cancellationToken = default);
}
