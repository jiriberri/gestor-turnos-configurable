# 04. Flujos Principales de la Aplicación

Este documento describe los procesos críticos del sistema desde la interacción en **Vue 3** hasta las validaciones de **`Domain`** y persistencia en **SQLite**.

---

## 1. Flujo de Reserva Pública del Cliente

El cliente accede sin registro ni contraseña mediante el enlace propio del profesional (`/reservar/{slug}`).

```mermaid
sequenceDiagram
    actor Cliente
    participant Vue as Frontend Vue 3 (/reservar/:slug)
    participant API as Backend API (.NET)
    participant Dom as Domain / Application
    participant DB as SQLite
    participant Notif as Adaptador Notificaciones (Outbox + wa.me)

    Cliente->>Vue: Abre enlace /reservar/{slug}
    Vue->>API: GET /api/public/{slug}
    API->>DB: Buscar Profesional activo + Servicios activos
    DB-->>API: Perfil y catálogo
    API-->>Vue: Datos del profesional y servicios

    Cliente->>Vue: Elige servicio y fecha
    Vue->>API: GET /api/public/{slug}/slots?servicioId=...&fecha=...
    API->>DB: Leer Disponibilidad, Bloqueos y Turnos activos
    API->>Dom: Calcular horarios disponibles (duración + buffer + anticipación)
    Dom-->>API: Lista de horarios válidos
    API-->>Vue: Horarios disponibles

    Cliente->>Vue: Elige horario e ingresa Nombre, Teléfono y Nota
    Vue->>API: POST /api/public/{slug}/turnos

    Note over API,DB: Transacción atómica en backend
    API->>Dom: Revalidar servicio activo, anticipación, bloqueos y solapamiento
    alt Horario disponible
        API->>DB: Guardar Turno (estado: Pendiente)
        API->>Notif: Registrar evento SolicitudRecibida + enlace wa.me
        Notif->>DB: Persistir fila en NOTIFICACION (Outbox)
        API-->>Vue: 201 Created (resumen de solicitud pendiente)
        Vue-->>Cliente: Pantalla "Solicitud recibida — Pendiente de confirmación"
    else Otro cliente tomó el horario justo antes
        API-->>Vue: 409 Conflict (horario no disponible)
        Vue->>API: Recargar slots disponibles del día
        Vue-->>Cliente: Aviso claro para elegir otro horario sin perder el servicio
    end
```

---

## 2. Lógica de Cálculo de Horarios Disponibles (*Slot Finder*)

Esta lógica vive 100% en **`Domain`** (sin dependencias de base de datos ni de reloj global) para ser verificada con tests unitarios rápidos.

```mermaid
flowchart TD
    A["Entrada: Profesional, Servicio activo, Fecha, Clock.Now"] --> B["Obtener franjas activas de DisponibilidadSemanal para ese día"]
    B --> C{"¿Hay franjas ese día?"}
    C -- No --> Z["Devolver lista vacía"]
    C -- Sí --> D["Restar intervalos de BloqueoHorario del día"]
    D --> E["Restar intervalos ocupados por Turnos activos (Pendiente / Confirmado) usando fin + buffer"]
    E --> F["Generar horarios candidatos dentro de cada tramo libre (paso configurable, ej. 15 o 30 min)"]
    F --> G["Filtrar: inicio >= Clock.Now + anticipacion_minima_minutos"]
    G --> H["Filtrar: la sesión completa (inicio + duracion) entra antes del fin de la franja y antes de cualquier bloqueo"]
    H --> I["Filtrar: intervalo ocupado (inicio hasta fin + buffer) no se solapa con el siguiente turno activo"]
    I --> J["Devolver slots disponibles ordenados"]
```

> **Regla fina sobre el *buffer* al final de la jornada:** la sesión del cliente debe terminar como máximo a la `hora_fin` de la franja de atención. El *buffer* se exige para separar un turno del siguiente turno activo (no obliga a cortar la última atención del día antes de tiempo si ya no hay nadie después).

---

## 3. Flujo de Gestión del Profesional (Pendientes y Notificaciones)

```mermaid
flowchart TD
    P["Profesional ingresa al Panel (/panel)"] --> L["Ve lista de Solicitudes Pendientes y Agenda"]
    L --> Accion{"¿Qué acción realiza?"}

    Accion -- Confirmar --> V1["Domain valida transición Pendiente -> Confirmado"]
    V1 --> G1["Guardar estado Confirmado en SQLite"]
    G1 --> N1["Registrar Notificación TurnoConfirmado + generar enlace wa.me"]

    Accion -- Rechazar --> V2["Domain valida transición Pendiente -> Rechazado"]
    V2 --> G2["Guardar estado Rechazado (libera hueco)"]
    G2 --> N2["Registrar Notificación TurnoRechazado + generar enlace wa.me"]

    Accion -- Reprogramar --> V3["Domain valida nuevo horario (excluyendo el propio turno)"]
    V3 --> Ok3{"¿Nuevo horario válido?"}
    Ok3 -- No --> Err3["Mostrar conflicto / horario inválido"]
    Ok3 -- Sí --> G3["Actualizar horario y liberar el anterior"]
    G3 --> N3["Registrar Notificación TurnoReprogramado + generar enlace wa.me"]

    Accion -- Cancelar --> V4["Domain valida transición -> Cancelado"]
    V4 --> G4["Guardar estado Cancelado (libera hueco)"]
    G4 --> N4["Registrar Notificación TurnoCancelado + generar enlace wa.me"]

    N1 & N2 & N3 & N4 --> WA["Visible en Bandeja Simulada (Outbox) + botón 'Abrir WhatsApp (wa.me)'"]
```

---

## 4. Flujo de Carga de Bloqueo Horario (con Detección de Conflictos)

Regla clave: **un bloqueo nunca cancela turnos automáticamente**.

```mermaid
flowchart TD
    B1["Profesional solicita crear BloqueoHorario (inicio, fin, motivo)"] --> B2["Domain valida inicio < fin"]
    B2 --> B3["Buscar Turnos activos (Pendiente / Confirmado) que se solapen con el bloqueo"]
    B3 --> B4{"¿Hay turnos en conflicto?"}
    B4 -- No --> B5["Guardar BloqueoHorario en SQLite"]
    B5 --> B6["Confirmar creación del bloqueo"]

    B4 -- Sí --> B7["Devolver advertencia con el detalle de turnos afectados"]
    B7 --> B8{"¿El profesional decide crear el bloqueo igual?"}
    B8 -- No --> B9["Cancelar alta del bloqueo (sin cambios)"]
    B8 -- Sí --> B10["Guardar BloqueoHorario SIN modificar ni cancelar los turnos existentes"]
    B10 --> B11["Mostrar lista de turnos afectados con accesos rápidos a Reprogramar o Cancelar"]
```
