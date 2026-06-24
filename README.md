# OMEDICALL Backend — Monolito .NET 10 VSA

Sandbox de entrenamiento: API de telemedicina monolítica en **Vertical Slice Architecture** (.NET 10, Minimal APIs, EF Core 10).

## Stack

- **.NET 10 LTS**, C# 14, Nullable `enable`, ImplicitUsings
- **Minimal APIs** + **TypedResults** (sin Controllers)
- **EF Core 10** + **Npgsql** (PostgreSQL)
- **JWT Bearer** authentication + **BCrypt.Net-Next** password hashing
- **FluentValidation** para DTOs
- **OpenAPI** nativo + **Scalar** UI (`/scalar` en dev)
- **Postgres 15** (pgvector)

## Arquitectura: Vertical Slice

```
src/Api/
├── Domain/              # User, Role, Specialty, Location, Doctor, Patient, Article, Notification
├── Infrastructure/      # OmedicallDbContext, OmedicallSeeder
├── Features/
│   ├── Auth/            # Login, Me endpoint
│   ├── Catalog/         # Specialties, Locations
│   ├── Providers/       # List doctors (read-only)
│   ├── Patients/        # My profile (read-only)
│   ├── Content/         # Articles
│   └── Notifications/   # List, mark read
├── Extensions/          # JWT config, service registration, endpoint mapping
└── Program.cs
```

## Endpoints (read-only Sprint 1)

```
POST   /api/auth/login                   Credenciales → JWT + user
GET    /api/auth/me                       User autenticado

GET    /api/catalog/specialties           10 especialidades
GET    /api/catalog/locations             4 sedes

GET    /api/providers                     5 médicos (sin filtros, sin detalle)
GET    /api/patients/me            [auth] Perfil básico del paciente

GET    /api/content/articles              Artículos del blog
GET    /api/content/articles/{slug}       Detalle artículo

GET    /api/notifications/me       [auth] Notificaciones del usuario
POST   /api/notifications/{id}/read [auth] Marcar notificación leída
```

**No implementado a propósito (ejercicio Jornada 2):**
- CU-01: Registro de paciente
- CU-02: Registro de médico
- CU-03: Perfil de salud del paciente
- CU-04: Búsqueda de médicos con filtros
- CU-07: Perfil completo del médico

## Ejecución

```bash
# Requisitos: .NET 10 SDK, Postgres corriendo en localhost:5432 (omedicall/omedicall/omedicall)
export PATH="$HOME/.dotnet:$PATH"  # Si se instaló en ~/.dotnet

# Compilar
dotnet build

# Ejecutar
dotnet run --project src/Api

# Health check
curl http://localhost:5000/health

# OpenAPI UI
curl http://localhost:5000/scalar  # o navega a http://localhost:5000/scalar
```

## Seed de datos

Al arrancar, `OmedicallSeeder` crea automáticamente:
- 1 admin, 5 pacientes, 5 médicos (DemoRoster)
- 10 especialidades + 4 sedes
- 3 artículos de blog
- 5 notificaciones por paciente

**Usuario demo:**
- Email: `juan.perez@omedicall.test`
- Contraseña: `Demo1234!`
- Roles: `patient`

## Convenciones

- **Español neutro** en comentarios y datos de demo
- **AsNoTracking()** en todas las queries de lectura
- **CancellationToken** propagado a métodos async
- Validadores FluentValidation registrados automáticamente
- Errores modelados con `Result<T>` y `Error` (DDD)
- GUIDs deterministas para seed cross-servicio (ya no hay database-per-service)

## CLAUDE.md

Ver `/backend/CLAUDE.md` para convenciones de desarrollo en pares con Claude Code.

## Notas

- **En memoria para tests**: sin Testcontainers/Docker. Usa `InMemory` si agrega tests formales.
- **JWT no tiene refresh tokens**: para sandbox, expiración simple.
- **Seed idempotente**: `EnsureCreated` + check `AnyAsync()`; sin migraciones (sandbox).
