using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace InventoryManagement.Infrastructure.Services;

public class SettingsService : ISettingsService
{
    // The default language is needed on every request (to pick the page language),
    // so it's kept in memory and only read from the database when it changes.
    private const string DefaultLanguageCacheKey = "settings:default-language";

    private readonly ApplicationDbContext _db;
    private readonly IMemoryCache _cache;

    public SettingsService(ApplicationDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<string> GetDefaultLanguageAsync(CancellationToken cancellationToken = default)
    {
        var language = await _cache.GetOrCreateAsync(DefaultLanguageCacheKey, async entry =>
        {
            // Safety net in case the row is changed outside the app.
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

            var settings = await _db.AppSettings
                .AsNoTracking()
                .SingleOrDefaultAsync(s => s.Id == AppSettings.SingleRowId, cancellationToken);
            return (settings ?? new AppSettings()).DefaultLanguage;
        });

        return language!;
    }

    public async Task SetDefaultLanguageAsync(string language, CancellationToken cancellationToken = default)
    {
        var settings = await _db.AppSettings
            .SingleOrDefaultAsync(s => s.Id == AppSettings.SingleRowId, cancellationToken);

        if (settings is null)
        {
            // The migration adds the row; this only covers a database where it was deleted.
            settings = new AppSettings();
            _db.AppSettings.Add(settings);
        }

        settings.DefaultLanguage = language;
        await _db.SaveChangesAsync(cancellationToken);

        _cache.Set(DefaultLanguageCacheKey, language, TimeSpan.FromMinutes(10));
    }
}
