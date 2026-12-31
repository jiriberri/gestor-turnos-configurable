namespace GestorTurnos.Application.Abstractions;

/// <summary>
/// Abstracción de tiempo actual en la zona horaria única del sistema.
/// Permite pruebas deterministas sin depender de DateTime.Now.
/// </summary>
public interface IClock
{
    DateTime Now { get; }
    string TimeZoneId { get; }
}
