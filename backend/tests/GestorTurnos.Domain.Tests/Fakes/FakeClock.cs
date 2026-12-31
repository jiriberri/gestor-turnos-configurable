using GestorTurnos.Application.Abstractions;

namespace GestorTurnos.Domain.Tests.Fakes;

public sealed class FakeClock : IClock
{
    public FakeClock(DateTime initialNow, string timeZoneId = "America/Argentina/Buenos_Aires")
    {
        Now = initialNow;
        TimeZoneId = timeZoneId;
    }

    public DateTime Now { get; private set; }
    public string TimeZoneId { get; }

    public void Set(DateTime newNow) => Now = newNow;

    public void AdvanceBy(TimeSpan delta) => Now = Now.Add(delta);
}
