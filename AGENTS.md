# Contexto del Proyecto: Gestor de Turnos Configurable (Base Verano)

## Objetivo
Desarrollar un sistema de gestión de turnos orientado a un profesional independiente que trabaja en un espacio compartido (inicialmente reflexología y drenaje linfático dentro de una peluquería), pero diseñado para que el catálogo de **Servicios** sea configurable y no esté cerrado a un solo rubro.

## Alcance y Roles
- **Profesional:** crea, edita y desactiva servicios (nombre, duración, precio opcional, notas) y administra disponibilidad, bloqueos y turnos (crear, reprogramar, cancelar, ver agenda).
- **Cliente:** accede mediante un enlace para reservar un servicio específico en un horario disponible, sin necesitar registro complejo, y recibe confirmación.
- **Notificaciones (WhatsApp):** abstraer el envío/recepción de mensajes detrás de una interfaz o adaptador desacoplado para poder probar el flujo completo sin depender inicialmente de integraciones externas complejas.

## Reglas de Trabajo con el Agente
1. No empezar a escribir código de una feature sin proponer primero un plan breve y las entidades/reglas afectadas.
2. Mantener separadas la lógica de negocio y validaciones de la capa de interfaz y persistencia.
3. Priorizar soluciones simples, legibles y testeables; evitar sobreingeniería prematura.
4. Explicar brevemente los cambios realizados y los supuestos asumidos en cada paso.