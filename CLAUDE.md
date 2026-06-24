# Backend OMEDICALL — .NET 10 VSA

Monolito de entrenamiento: un solo `src/Api` con Vertical Slice Architecture.

## Patrón VSA por feature

Cada feature vive en `src/Api/Features/<Feature>/<Action>/`:
- `<Action>Endpoint.cs` — Minimal API route + TypedResults (no Controllers)
- `<Action>Request.cs` / `<Action>Response.cs` — DTOs
- `<Action>Validator.cs` — FluentValidation
- `<Action>Handler.cs` — lógica (si hay)

Registra endpoints en `Features/<Feature>/<Feature>Endpoints.cs` con extension method `Map<Feature>Endpoints`.

## Do / Don't

### ✅ DO
- Minimal APIs (`MapGet`, `MapPost`) + `TypedResults` (no `Results.Ok`/`BadRequest` directo)
- `AsNoTracking()` en **todas** las queries de lectura
- `CancellationToken` propagado a async methods
- FluentValidation + validators registrados en `AddApiServices`
- EF Core 10 + Npgsql
- JWT Bearer + `ClaimsPrincipal` en handlers

### ❌ DON'T
- Controllers — use Minimal APIs
- Swashbuckle — use OpenAPI nativo + Scalar
- `Result.Ok()` — use `Results.Ok()`
- `.Result` / `.Wait()` en async code
- Migraciones — use `EnsureCreated` en seed
- DbContext inyectado en singletons

## Patrón de error global

```csharp
public sealed record Error(string Code, string Message);
public class Result<T> { public T Value { get; } public bool IsSuccess { get; } }

// En handler:
if (condition) 
  return Result.Failure<LoginResponse>(Error.Unauthorized("Mensaje"));
return Result.Success(responseObject);
```

## Tests

Omitidos en Sprint 1. Si agrega: xUnit 3 + en-memory DbContext, **sin Testcontainers**.

## Conexión

- Postgres: `Server=localhost;Port=5432;Database=omedicall;User Id=omedicall;Password=omedicall;`
- JWT Key: `omedicall-sandbox-super-secret-key-please-change-1234567890` (en appsettings)
- Escucha: `http://localhost:5000` (configurable en `appsettings.json`)
