# 02. Modelo de Datos y Entidades del Dominio

El diseño es **multi-profesional**: cada `PROFESIONAL` opera como un espacio independiente con su propio enlace público (`slug`), su catálogo de servicios, su disponibilidad semanal, sus bloqueos y su agenda.

---

## Diagrama Entidad-Relación (ER)

```mermaid
erDiagram
    PROFESIONAL ||--o{ SERVICIO : ofrece
    PROFESIONAL ||--o{ DISPONIBILIDAD_SEMANAL : define
    PROFESIONAL ||--o{ BLOQUEO_HORARIO : registra
    PROFESIONAL ||--o{ TURNO : gestiona
    PROFESIONAL ||--o{ NOTIFICACION : genera
    SERVICIO ||--o{ TURNO : "es reservado en"
    TURNO ||--o{ NOTIFICACION : dispara

    PROFESIONAL {
        guid id PK
        string nombre
        string slug UK
        string email UK
        string password_hash
        string telefono_whatsapp
        int buffer_minutos
        int anticipacion_minima_minutos
        bool requiere_confirmacion_manual
        bool activo
        datetime creado_en
    }

    SERVICIO {
        guid id PK
        guid profesional_id FK
        string nombre
        int duracion_minutos
        decimal precio_opcional
        string notas
        bool activo
        datetime creado_en
    }

    DISPONIBILIDAD_SEMANAL {
        guid id PK
        guid profesional_id FK
        int dia_semana
        time hora_inicio
        time hora_fin
        bool activo
    }

    BLOQUEO_HORARIO {
        guid id PK
        guid profesional_id FK
        datetime fecha_hora_inicio
        datetime fecha_hora_fin
        string motivo
        datetime creado_en
    }

    TURNO {
        guid id PK
        guid profesional_id FK
        guid servicio_id FK
        string servicio_nombre_snapshot
        int servicio_duracion_snapshot
        int buffer_aplicado_minutos
        datetime fecha_hora_inicio
        datetime fecha_hora_fin
        datetime fecha_hora_fin_con_buffer
        string estado
        string cliente_nombre
        string cliente_telefono
        string notas_cliente
        string notas_profesional
        datetime creado_en
        datetime actualizado_en
    }

    NOTIFICACION {
        guid id PK
        guid profesional_id FK
        guid turno_id FK
        string tipo_evento
        string destinatario_telefono
        string mensaje
        string enlace_wa_me
        string estado
        datetime creado_en
        datetime enviado_en
    }
```

---

## Decisiones de Modelado Importantes

### 1. Inmutabilidad histórica mediante *snapshots* en `TURNO`
Si un profesional edita o desactiva un servicio (por ejemplo, cambia "Reflexología" de 45 a 60 minutos o le modifica el nombre), los turnos **ya agendados o pasados** no deben deformarse. Por eso `TURNO` guarda:
- `servicio_id`: referencia al servicio original.
- `servicio_nombre_snapshot` y `servicio_duracion_snapshot`: foto del servicio al momento de la reserva.
- `buffer_aplicado_minutos`: foto del *buffer* vigente cuando se creó o reprogramó el turno.

### 2. Separación entre duración visible y ocupación real (*buffer*)
Para no confundir al cliente ni solapar sesiones:
- `fecha_hora_fin = fecha_hora_inicio + servicio_duracion_snapshot` → es el horario real de la sesión que ve el cliente (ej. `15:00` a `15:45`).
- `fecha_hora_fin_con_buffer = fecha_hora_fin + buffer_aplicado_minutos` → es el intervalo real que bloquea la agenda del profesional para calcular disponibilidad y evitar solapamientos (ej. `15:00` a `16:00` si el buffer es de 15 min).

### 3. Múltiples franjas en un mismo día (`DISPONIBILIDAD_SEMANAL`)
Modelar `DISPONIBILIDAD_SEMANAL` como tabla separada permite configurar horarios cortados sin hacks (por ejemplo: Martes de `09:00` a `12:30` y Martes de `15:00` a `19:30`).
- Regla de validación: `hora_inicio < hora_fin` y las franjas activas de un mismo profesional en el mismo `dia_semana` no deben solaparse entre sí.

### 4. Clientes sin cuenta propia (por ahora)
Como el cliente reserva sin registro ni contraseña, sus datos mínimos (`cliente_nombre`, `cliente_telefono`) viven directamente en `TURNO`. Si más adelante se quisiera un historial CRM de clientes, se podrá extraer una entidad `CLIENTE` normalizando por `(profesional_id, cliente_telefono)` sin romper la experiencia sin login.

### 5. Tabla `NOTIFICACION` como *Outbox*
Cada evento relevante del turno (`SolicitudRecibida`, `TurnoConfirmado`, `TurnoRechazado`, `TurnoReprogramado`, `TurnoCancelado`) registra una fila en `NOTIFICACION` con:
- El texto formateado (sin rubros hardcodeados).
- El `enlace_wa_me` listo para abrir en WhatsApp en un clic.
- El `estado` (`Simulado`, `Pendiente`, `Enviado`, `Fallido`) para soportar hoy la bandeja de pruebas y mañana el envío automático con reintentos.

### 6. Índices clave previstos para SQLite
- `PROFESIONAL(slug)` único → resolución rápida de `/reservar/{slug}`.
- `SERVICIO(profesional_id, activo)` → listado rápido del catálogo público.
- `TURNO(profesional_id, fecha_hora_inicio, fecha_hora_fin_con_buffer)` → detección veloz de solapamientos y cálculo de slots.
- `BLOQUEO_HORARIO(profesional_id, fecha_hora_inicio, fecha_hora_fin)` → cruce rápido de bloqueos por rango de fechas.
