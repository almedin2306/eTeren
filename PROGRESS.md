# Progress

Claude updates this file at the end of every phase (`/end-phase`). Keep it short: it is loaded into every session.

## Current phase

Phase 3: Authentication. Not started.

## Phases

| # | Phase | Status |
| --- | --- | --- |
| 0 | Repository and Docker skeleton | Done |
| 1 | Database | Done |
| 2 | Messaging and ML proof | Done |
| 3 | Authentication | Not started |
| 4 | Desktop shell, reference data, species | Not started |
| 5 | Users and mobile shell | Not started |
| 6 | Notifications | Not started |
| 7 | Observations and field sessions | Not started |
| 8 | Identification and verification | Not started |
| 9 | Field trips and registrations | Not started |
| 10 | CSV export | Not started |
| 11 | Species recognition | Not started |
| 12 | Community | Not started |
| 13 | Map, statistics, dashboard | Not started |
| 14 | Reports | Not started |
| 15 | Hardening and submission | Not started |

## Environment

- .NET 10 LTS (`global.json`: 10.0.100 + rollForward latestFeature, also copied into Docker builds; Docker uses SDK 10.0.405, local machine has 10.0.102); Flutter 3.50.2; Docker 29.10, Compose v5.8.
- Images: dotnet sdk `10.0.405-noble`, aspnet/runtime `10.0.16-noble`, mssql `2022-CU27-ubuntu-22.04`, rabbitmq `4.4.1-management`, smtp4dev `3.16.1`.
- Packages: Swashbuckle.AspNetCore 11.0.1, RabbitMQ.Client 7.3.0 (in Services), Microsoft.ML.Vision 6.0.0 + SciSharp.TensorFlow.Redist 2.11.4 (Worker, Trainer), Microsoft.Extensions.* 10.0.15, EF Core (SqlServer, Design, HealthChecks) 10.0.16, BCrypt.Net-Next 4.2.0. EF 11 is out but targets .NET 11, so EF stays on 10.x.
- `dotnet-ef` 10.0.16 is a local tool (`dotnet-tools.json` in the repo root; run `dotnet tool restore` once).

## Decisions

- `.env` keys are flat upper-case names; each options class reads its keys once at startup (`FromConfiguration`) and fails fast naming the missing variable. Options that services inject are registered as singletons.
- `SQL_CONNECTION_STRING` interpolates `${MSSQL_SA_PASSWORD}`, so the SA password lives in one place.
- `/health` is mapped with `MapHealthChecks` (not a controller) and is the only anonymous endpoint besides login, register and reset; Docker and the reviewer need it without a token. It checks the database through the DbContext.
- API container runs in Production (no stack traces); Swagger is enabled in all environments for the reviewer. API is plain HTTP, host port 5000 -> container 8080.
- Microsoft.AspNetCore.OpenApi removed (conflicts with Swashbuckle 11); Swagger UI comes from Swashbuckle.
- Logging: built-in console logger, single line, UTC timestamps, configured in appsettings.json (no secrets there).
- Docker build context is the repo root (the Worker image copies `models/`).
- Options classes and their `.env` parsing live in eTeren.Model because it is the only project shared by API and Worker (both need RabbitMQ options).
- `.gitignore` ignores only the root `/data/` (ML training photos), not every `data` folder.
- Schema (approved 2026-12-10): 22 main + 15 reference tables, 62 FKs. Every FK has an explicit delete rule: Restrict, except Cascade for pure children (images, photos, prediction candidates, model classes, UserRole, FieldTripSubcategory) and SetNull for `Post.ObservationId` and `SpeciesPrediction.ObservationId` (an owner may delete a Pending observation that a post or prediction points to).
- FieldSession has a required `Name` ("Podveležje plateau", mockup m02) and an optional `PlaceName`. FieldTripRegistration stores `CancelledById` (user or organiser). A verification request always names an occupation; the title is optional; approval sets both.
- Business rules are also enforced by filtered unique indexes (one main image per species, one active session per user, one Pending/Confirmed registration per trip and user, one active ML model). They have their own names (`IX_..._ActivePerUser`, `IX_..._MainPerSpecies`, `IX_..._ActivePerTripAndUser`) next to a plain index on the same leading column, because SQL Server does not use a filtered index for ordinary lookups or FK checks.
- Seeder: a reference table that is empty at startup is filled again (an empty lookup table means a broken database, forms cannot work without it). Test accounts find their city by (country, name); a missing reference row stops startup with a message naming it.
- No CHECK constraints for numeric ranges yet (capacity, count, probability, date order): the services validate them, and the limits get named constants in phases 7 and 9; a CHECK with literal numbers would be a magic number.
- `User.Phone` is NOT NULL, so the register form (phase 3) and the user forms (phase 5) must mark phone as required.
- `DatabaseOptions` is read once in Program.cs and used only for `AddDbContext` (not registered in DI, nothing injects it). Enums stored as int, values start at 1. All strings have a max length. A converter marks every DateTime read from SQL as UTC.
- Observation uses `ReviewedById/ReviewedAt` (covers verify and reject). Notification has no entity-type column; the target is derived from `Type`. A new identification by the same user replaces the old one (unique ObservationId+UserId). `FieldSession.StartedAt` is its creation time.
- Observation place: the server sets `CityId` to the nearest seeded city (City has coordinates), null when none is close. `User.Title` (e.g. "Dr.") is set when a verification request is approved. `FieldTrip.MeetingPointName` is required. Users may pick an occupation in their profile; approval confirms it and sets `IsVerifiedResearcher`.
- Mockup d4 says target subcategories are "Used for recommendations and filtering"; there are no recommendations in PRIJAVA, so the text becomes "Used for filtering" in phase 9.
- Roles: every non-admin account has `User`; researchers also have `Researcher`; admin has only `Admin`.
- Seeding: one idempotent runtime seeder (no `HasData`) so there is a single BCrypt hash format; it runs in one transaction after `MigrateAsync` on API startup (`DatabaseInitializer`). Only the API migrates; the Worker never does.
- Design-time factory uses `UseSqlServer()` without a connection string: adding a migration never connects to a database.
- EF SQL command logging is set to Warning in appsettings to keep the console readable.
- RabbitMQ code lives in `eTeren.Services/Messaging` (one singleton `RabbitMqConnection`, `IMessagePublisher` with publisher confirms, durable queues, persistent JSON messages); the Worker references Services. Queue names in `QueueNames`, message contracts in `eTeren.Model/Messages`.
- Consumers derive from `MessageConsumer<T>` in `eTeren.Services/Messaging` (the API needs it too for completion events in phase 6): prefetch 1, manual ack, in-process retry after 1, 2, 4, 8 s for any failure except shutdown, then the reason is logged and the message removed (phase 11 adds marking the job Failed). `MessageSerializer.Options` respects nullable annotations and required constructor parameters, so invalid JSON or a missing value is rejected at once without retry.
- `FileStorage` (Services/Files) turns stored relative paths into full paths and refuses rooted paths and paths that leave the storage root.
- The publisher opens a confirmed channel and declares the queue on every publish (two extra round trips). Accepted at this message volume: simpler than sharing a channel, which is not thread-safe.
- The Trainer writes progress with `Console.WriteLine`: it is a console tool run by hand, not a service, so `ILogger` would add nothing. Its top-N accuracy and the Worker suggestions share `SpeciesModelSettings.SuggestionCount`.
- ML: Microsoft.ML.Vision 6.0.0 with SciSharp.TensorFlow.Redist 2.11.4 (matches TensorFlow.NET 0.100.2); proven on Windows and in the noble container. The model input/output classes are shared in `eTeren.Model/Ml`; the input is raw image bytes; class names are read from the model (Score slot names), so nothing is hard-coded. Worker image is published for linux-x64 only (985 MB instead of 1.32 GB).
- `models/species-model.zip` (22 MB) is the throwaway proof model (2 grasshopper species, 25 iNaturalist photos each, `data/proof/`); phase 11 replaces it. Trainer: `dotnet run --project backend/eTeren.ML.Trainer -- <data folder> <model file>`, 70/15/15 split, seed 42, workspace in the temp folder.
- Shared volume `file-storage` mounted at `FILE_STORAGE_PATH` in API and Worker; the Dockerfiles create that folder owned by the app user (build arg from .env) so the non-root user can write to a new volume.
- Phase 2 "Done when" was shown with a temporary `POST /dev/species-prediction` (removed): the prediction is visible in the Worker log; the real flow (database, SignalR, polling) is phase 11. `FileStorageOptions` is registered only in the Worker until the API gets uploads (phase 7).

## Open issues

- Transitional, by design: `IMessagePublisher` in the API has no caller until phase 3 (reset e-mail); the prediction consumer has no producer until phase 11.

## Last session

- 2026-12-13: phase 2 done (shared RabbitMQ connection, confirmed publisher, `MessageConsumer<T>` with 1-2-4-8 s retry, `FileStorage`, shared volume, `eTeren.ML.Trainer` with MobileNet V2 transfer learning, proof model loaded in the Worker container; prediction from Docker shown, test endpoint removed; one review round fixed). Next: `/start-phase 3` (register, login, refresh, logout with revocation, password reset e-mail through the Worker, current-user service, role policies).
