# 03. Ciclo de Vida y Estados del Turno

Toda transición de estado se valida exclusivamente en la capa **`Domain`**. Ningún controller ni pantalla puede forzar un cambio de estado inválido.

---

## Diagrama de Estados (`Turno`)

```mermaid
stateDiagram-v2
    [*] --> Pendiente : Cliente solicita turno (confirmación manual)
    [*] --> Confirmado : Profesional crea turno manual / confirmación automática

    Pendiente --> Confirmado : Profesional confirma
    Pendiente --> Rechazado : Profesional rechaza
    Pendiente --> Cancelado : Profesional cancela
    Pendiente --> Pendiente : Profesional reprograma horario

    Confirmado --> Confirmado : Profesional reprograma horario
    Confirmado --> Completado : Profesional marca como atendido
    Confirmado --> Cancelado : Profesional cancela

    Rechazado --> [*]
    Cancelado --> [*]
    Completado --> [*]
```

---

## Matriz de Reglas por Estado

| Estado | ¿Ocupa hueco en agenda? | ¿Se puede reprogramar? | ¿Es estado final? | Evento de notificación generado |
|---|---|---|---|---|
| **`Pendiente`** | **Sí** (duración + buffer) | Sí (solo profesional) | No | `SolicitudRecibida` (al crearse) |
| **`Confirmado`** | **Sí** (duración + buffer) | Sí (solo profesional) | No | `TurnoConfirmado` / `TurnoReprogramado` |
| **`Completado`** | Histórico (ya ocurrió) | No | **Sí** | *(Opcional a futuro: seguimiento)* |
| **`Rechazado`** | **No** (libera el horario) | No | **Sí** | `TurnoRechazado` |
| **`Cancelado`** | **No** (libera el horario) | No | **Sí** | `TurnoCancelado` |

---

## Invariantes y Casos Borde del Ciclo de Vida

1. **Reserva temporal en `Pendiente`:** mientras una solicitud está `Pendiente`, bloquea el rango horario (`[inicio, fin + buffer]`) para evitar que dos clientes soliciten exactamente el mismo horario antes de que el profesional responda.
2. **Liberación inmediata:** al pasar a `Rechazado` o `Cancelado`, el hueco vuelve a estar disponible automáticamente en el cálculo de slots.
3. **Reprogramación sin auto-colisión:** cuando el profesional mueve un turno (por ejemplo, lo corre 15 minutos), la validación de solapamientos **excluye al propio turno** que se está moviendo y valida disponibilidad en el nuevo intervalo.
4. **Estados finales inmutables:** un turno `Rechazado`, `Cancelado` o `Completado` no puede confirmarse, cancelarse de nuevo ni reprogramarse. Si el cliente quiere otro horario, se crea un turno nuevo.
5. **Turnos manuales del profesional:** cuando el profesional carga un turno directamente desde su panel, nace en estado **`Confirmado`** (no tiene sentido aprobarse a sí mismo).
6. **Preparado para confirmación automática futura:** si el profesional cambia su configuración `requiere_confirmacion_manual = false`, el caso de uso `SolicitarTurno` crea el turno directamente en `Confirmado` sin modificar esta máquina de estados.
7. **Solicitud `Pendiente` vencida:** si pasa la fecha/hora de un turno `Pendiente` sin respuesta, deja de bloquear horarios futuros y el panel lo muestra como pendiente vencido para que el profesional lo cierre (`Rechazado` o `Cancelado`).
