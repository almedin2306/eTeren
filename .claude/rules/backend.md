---
paths:
  - "backend/**"
  - "docker-compose.yml"
---

# Backend rules (from the RS II course rules)

- Controller -> service -> DbContext. No business logic and no DbContext in controllers.
- Services using DbContext are Scoped. Several `SaveChangesAsync` calls in one operation run in an explicit transaction.
- Return DTOs, never entities, never `dynamic`. Entity, DTO and request use the same shape (`CityId` everywhere).
- Throw `BusinessException`, `NotFoundException` or `ForbiddenException`; one middleware maps them to HTTP status codes. Never expose stack traces outside Development.
- Status changes go through the central state machine class for that entity. Store who decided and when; rejection needs a reason and a notification.
- Every list endpoint has a search object with filters and pagination; page size is capped at 100. List DTOs carry no large data.
- `[Authorize]` on every controller; `[AllowAnonymous]` only on login, register, password reset. Role names from the static `Roles` class. User id only from `ICurrentUserService` (token).
- Validate all input on the server. Uploads check MIME type and magic bytes; file download checks ownership.
- Async everywhere with async EF methods. No `.Result`, `.Wait()`, `Thread.Sleep`, `Task.Run` fire-and-forget. No queries in loops; aggregates in one `GroupBy`.
- `DateTime.UtcNow` only. `ILogger<T>` only. `IMemoryCache` for reference data. Configuration read once into options classes from `.env`.
- RabbitMQ: one shared connection, `AsyncEventingBasicConsumer`, retry with exponential backoff, no empty catch blocks.
- Docker images with explicit version tags. Never `latest`.
- After changing the model: add a migration, run it, update the seeder.
