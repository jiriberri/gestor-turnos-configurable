# 01. Arquitectura del Sistema

## Enfoque Arquitectónico
El sistema sigue una **Arquitectura Limpia (Clean Architecture) pragmática** separada en cuatro proyectos/capas en el backend **.NET (C#)** y un cliente desacoplado en **Vue 3 (JavaScript)**.

El principio rector es la **Regla de Dependencia**:
- **`Domain`** no depende de nada (ni de EF Core, ni de SQLite, ni de ASP.NET, ni de WhatsApp).
- **`Application`** coordina casos de uso usando únicamente el `Domain` e interfaces (*puertos*).
- **`Infrastructure`** implementa esas interfaces (persistencia en **SQLite**, reloj del sistema y adaptadores de notificación).
- **`Api`** expone endpoints REST en HTTP/JSON y delega toda la lógica a `Application`.

---

## Diagrama de Arquitectura General

```mermaid
flowchart TB
    subgraph Usuarios["Usuarios"]
        Cliente["Cliente (Navegador / Celular)"]
        Profesional["Profesional (Navegador / Celular)"]
    end

    subgraph Frontend["Frontend — Vue 3 + Vite (JavaScript)"]
        PublicUI["Ruta Pública (/reservar/:slug)"]
        AdminUI["Panel del Profesional (/panel)"]
        ApiClient["Cliente HTTP (REST / JSON)"]
        PublicUI --> ApiClient
        AdminUI --> ApiClient
    end

    subgraph Backend["Backend — .NET (C# / ASP.NET Core Web API)"]
        API["Capa Api (Controllers, DTOs, Auth, Middleware)"]
        APP["Capa Application (Casos de Uso + Interfaces/Puertos)"]
        DOM["Capa Domain (Entidades, Estados, Reglas, Motor de Slots)"]

        subgraph Infra["Capa Infrastructure (Adaptadores)"]
            RepoSQL["Repositorios EF Core"]
            NotifSim["Adaptador Simulado (Outbox + wa.me)"]
            NotifWA["Adaptador WhatsApp API (Fase 6)"]
            ClockImpl["SystemClock"]
        end
    end

    subgraph Externos["Almacenamiento y Servicios Externos"]
        SQLite[("Base de Datos SQLite")]
        WhatsApp["WhatsApp Cloud API (Futuro)"]
    end

    Cliente --> PublicUI
    Profesional --> AdminUI
    ApiClient -->|"HTTP / JSON"| API

    API --> APP
    APP --> DOM
    RepoSQL -.->|"Implementa IRepositories"| APP
    NotifSim -.->|"Implementa INotificationSender"| APP
    NotifWA -.->|"Implementa INotificationSender"| APP
    ClockImpl -.->|"Implementa IClock"| APP

    Infra --> DOM
    RepoSQL --> SQLite
    NotifSim --> SQLite
    NotifWA --> WhatsApp
```

---

## Responsabilidades por Capa

| Capa | Qué SÍ contiene | Qué NO debe contener |
|---|---|---|
| **`Domain`** | Entidades (`Profesional`, `Servicio`, `Turno`, `DisponibilidadSemanal`, `BloqueoHorario`, `Notificacion`), enums de estado, invariantes de negocio, motor puro de cálculo de horarios disponibles. | Consultas SQL, atributos de EF Core innecesarios, lógica HTTP, dependencias a librerías externas de red o UI. |
| **`Application`** | Casos de uso (`SolicitarTurno`, `ConfirmarTurno`, `ReprogramarTurno`, `ObtenerSlotsDisponibles`, etc.), DTOs de entrada/salida de aplicación e interfaces (`ITurnoRepository`, `INotificationSender`, `IClock`). | Controladores HTTP, SQL directo, detalles de Vue o de WhatsApp. |
| **`Infrastructure`** | `AppDbContext` (EF Core + SQLite), migraciones, implementación de repositorios, adaptador de notificaciones simulado (*outbox* + generador de links `wa.me`), futuro adaptador de WhatsApp API. | Reglas de negocio (ej. decidir si dos turnos se solapan o si una transición de estado es válida). |
| **`Api`** | Endpoints REST, mapeo HTTP ↔ Application, autenticación del profesional, manejo centralizado de errores (ej. 400, 404, 409 Conflict). | Lógica de negocio ni acceso directo a `AppDbContext`. |
| **`Frontend (Vue 3)`** | Vistas de reserva pública (`/reservar/:slug`), panel del profesional (`/panel`), validaciones de UX y consumo de la API. | Reglas críticas de negocio como única barrera (toda validación crítica se revalida en Backend). |

---

## Estructura de Carpetas Proyectada

```text
gestor-turnos-configurable/
├── docs/                                  # Documentación viva y diagramas Mermaid
│   ├── 01-arquitectura.md
│   ├── 02-modelo-datos.md
│   ├── 03-estados-turno.md
│   └── 04-flujos-principales.md
├── backend/                               # Solución .NET
│   ├── GestorTurnos.sln
│   └── src/
│       ├── GestorTurnos.Domain/           # Núcleo puro de negocio
│       ├── GestorTurnos.Application/      # Casos de uso e interfaces (puertos)
│       ├── GestorTurnos.Infrastructure/   # EF Core + SQLite + Notificaciones
│       └── GestorTurnos.Api/              # ASP.NET Core Web API
│   └── tests/
│       ├── GestorTurnos.Domain.Tests/     # Tests unitarios puros (xUnit)
│       └── GestorTurnos.Integration.Tests/# Tests de integración (SQLite en memoria/archivo)
└── frontend/                              # Aplicación Vue 3 + Vite (JavaScript)
    ├── src/
    │   ├── api/                           # Clientes HTTP hacia la API .NET
    │   ├── router/                        # Rutas públicas (/reservar/:slug) y privadas (/panel)
    │   ├── views/                         # Pantallas principales
    │   └── components/                    # Componentes reutilizables
    └── package.json
```

---

## Decisiones Técnicas Clave (ADRs Resumidos)
1. **Desacople de notificaciones (`INotificationSender`):** permite completar y verificar todo el sistema con un adaptador simulado (*outbox* en SQLite + links `wa.me`) y enchufar WhatsApp API en la última fase cambiando solo configuración/DI.
2. **`IClock` inyectable:** evita llamadas directas a `DateTime.Now` dentro del dominio para que los tests de anticipación mínima y horarios pasados sean 100% deterministas.
3. **SQLite detrás de repositorios:** brinda desarrollo local sin servidor externo y permite migrar luego a SQL Server o PostgreSQL cambiando solo el proveedor de EF Core en `Infrastructure`.
