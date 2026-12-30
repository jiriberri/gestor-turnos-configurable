# Contexto del Proyecto: Gestor de Turnos Configurable (Base Verano)

## Objetivo
Desarrollar un sistema profesional de gestión de turnos **multi-profesional y configurable por rubro**. Cada profesional administra su propio catálogo de **Servicios** y su agenda de manera independiente (como si operara en un espacio individual), sin acoplar el dominio a un rubro o lugar físico puntual. El primer caso de uso real será reflexología y drenaje linfático, pero el diseño debe soportar cualquier servicio (masajes, depilación, estética, etc.).

## Alcance, Roles y Reglas de Negocio Acordadas
- **Profesional:**
  - Cuenta con su propio perfil y enlace público de reservas (ej. `/reservar/{slug}`).
  - Crea, edita y desactiva servicios (nombre, duración, precio opcional informativo, notas).
  - Administra disponibilidad semanal, tiempo de preparación/descanso entre turnos (*buffer*), anticipación mínima de reserva y bloqueos puntuales.
  - Gestiona turnos: confirmar o rechazar solicitudes pendientes, crear manualmente, reprogramar, cancelar y ver agenda.
  - Atención 1 a 1 en su agenda (sin solapamientos entre turnos activos).
  - Los bloqueos horarios **no cancelan turnos automáticamente**: el sistema advierte los conflictos para que el profesional decida.
- **Cliente:**
  - Accede mediante el enlace público del profesional para solicitar un turno en un horario disponible, **sin registro ni contraseñas**.
  - Las reservas ingresan inicialmente en estado **`Pendiente`** (ocupando el horario mientras el profesional las confirma o rechaza; se deja prevista la configuración de confirmación automática a futuro).
  - Reprogramaciones y cancelaciones las gestiona el profesional en esta primera versión.
- **Restricciones iniciales:**
  - Sin pagos ni señas online (el precio es solo informativo).
  - Zona horaria única.
- **Notificaciones (WhatsApp):**
  - Abstraer el envío/recepción detrás de una interfaz desacoplada.
  - Primera etapa: adaptador simulado (*outbox* persistido en base de datos y visible en el panel) + generación de enlaces `wa.me` prearmados; futura integración con WhatsApp API sin modificar el dominio.

## Stack Tecnológico
- **Frontend:** Vue 3 (Vite) con **JavaScript**, consumiendo API REST.
- **Backend:** **.NET (C# / ASP.NET Core Web API)** con separación de capas (`Domain`, `Application`, `Infrastructure`, `Api`) y tests automatizados (`xUnit`).
- **Base de datos:** **SQLite** (a través de EF Core y repositorios desacoplados, permitiendo migrar a SQL Server o PostgreSQL sin afectar el dominio).

## Reglas de Trabajo con el Agente
1. No empezar a escribir código de una feature sin proponer primero un plan breve y las entidades/reglas afectadas.
2. Mantener separadas la lógica de negocio y validaciones de la capa de interfaz y persistencia.
3. Priorizar soluciones simples, legibles y testeables; evitar sobreingeniería prematura.
4. Explicar brevemente los cambios realizados y los supuestos asumidos en cada paso.
5. Mantener actualizados los diagramas y documentación de diseño (`docs/`) ante cambios relevantes de dominio, estados o arquitectura.
6. Mantener actualizado `.gitignore` a medida que el proyecto crece con nuevas herramientas, artefactos o archivos locales.