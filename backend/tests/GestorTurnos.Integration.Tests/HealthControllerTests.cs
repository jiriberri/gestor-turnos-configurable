using GestorTurnos.Api.Controllers;
using GestorTurnos.Infrastructure.Time;
using Microsoft.AspNetCore.Mvc;

namespace GestorTurnos.Integration.Tests;

public class HealthControllerTests
{
    [Fact]
    public void Get_ConSystemClock_RetornaOkConZonaHorariaConfigurada()
    {
        var clock = new SystemClock("America/Argentina/Buenos_Aires");
        var controller = new HealthController(clock);

        var result = controller.Get();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        Assert.False(string.IsNullOrWhiteSpace(clock.TimeZoneId));
    }
}
