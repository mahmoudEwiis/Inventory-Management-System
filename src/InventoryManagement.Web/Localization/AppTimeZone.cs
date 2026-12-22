namespace InventoryManagement.Web.Localization;

/// <summary>
/// Dates are stored in UTC and shown in one time zone, the "TimeZone" setting in
/// appsettings.json: the server may be in another country than the warehouse.
/// </summary>
public class AppTimeZone
{
    private readonly TimeZoneInfo _zone;

    public AppTimeZone(IConfiguration configuration)
    {
        _zone = TimeZoneInfo.FindSystemTimeZoneById(configuration["TimeZone"] ?? "UTC");
    }

    public DateTime FromUtc(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), _zone);

    /// <summary>The moment a day starts here, in UTC.</summary>
    public DateTime StartOfDayUtc(DateOnly day)
    {
        var midnight = day.ToDateTime(TimeOnly.MinValue);

        // In Egypt the clock skips from 00:00 to 01:00 when summer time starts.
        if (_zone.IsInvalidTime(midnight))
        {
            midnight = midnight.AddHours(1);
        }

        return TimeZoneInfo.ConvertTimeToUtc(midnight, _zone);
    }
}
