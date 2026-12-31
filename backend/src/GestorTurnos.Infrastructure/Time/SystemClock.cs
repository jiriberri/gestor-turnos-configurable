using GestorTurnos.Application.Abstractions;

namespace GestorTurnos.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public const string DefaultTimeZoneId = "America/Argentina/Buenos_Aires";

    private readonly TimeZoneInfo _timeZone;

    public SystemClock(string? timeZoneId = null)
    {
        var requestedId = string.IsNullOrWhiteSpace(timeZoneId)
            ? DefaultTimeZoneId
            : timeZoneId.Trim();

        _timeZone = ResolveTimeZone(requestedId);
        TimeZoneId = _timeZone.Id;
    }

    public string TimeZoneId { get; }

    public DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _timeZone);

    private static TimeZoneInfo ResolveTimeZone(string timeZoneId)
    {
        if (TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var found))
        {
            return found;
        }

        if (TimeZoneInfo.TryFindSystemTimeZoneById("Argentina Standard Time", out var argentinaFallback))
        {
            return argentinaFallback;
        }

        return TimeZoneInfo.Local;
    }
}
