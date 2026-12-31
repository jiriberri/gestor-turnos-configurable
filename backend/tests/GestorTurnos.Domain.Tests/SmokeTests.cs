using GestorTurnos.Domain.Common;
using GestorTurnos.Domain.Tests.Fakes;

namespace GestorTurnos.Domain.Tests;

public class SmokeTests
{
    [Fact]
    public void FakeClock_AvanzaTiempoDeFormaDeterminista()
    {
        var inicio = new DateTime(2026, 5, 10, 14, 0, 0);
        var clock = new FakeClock(inicio);

        clock.AdvanceBy(TimeSpan.FromMinutes(45));

        Assert.Equal(new DateTime(2026, 5, 10, 14, 45, 0), clock.Now);
        Assert.Equal("America/Argentina/Buenos_Aires", clock.TimeZoneId);
    }

    [Fact]
    public void DomainException_PreservaMensajeDeRegla()
    {
        var ex = new DomainException("La duración del servicio debe ser mayor a cero.");

        Assert.Equal("La duración del servicio debe ser mayor a cero.", ex.Message);
    }
}
