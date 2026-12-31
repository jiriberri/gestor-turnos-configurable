using GestorTurnos.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace GestorTurnos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HealthController : ControllerBase
{
    private readonly IClock _clock;

    public HealthController(IClock clock)
    {
        _clock = clock;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "ok",
            service = "GestorTurnos.Api",
            timestamp = _clock.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
            timeZone = _clock.TimeZoneId
        });
    }
}
