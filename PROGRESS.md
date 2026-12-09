# Progress

Claude updates this file at the end of every phase (`/end-phase`). Keep it short: it is loaded into every session.

## Current phase

Phase 1: Database. Not started.

## Phases

| # | Phase | Status |
| --- | --- | --- |
| 0 | Repository and Docker skeleton | Done |
| 1 | Database | Not started |
| 2 | Messaging and ML proof | Not started |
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
- Packages: Swashbuckle.AspNetCore 11.0.1, Microsoft.Data.SqlClient 8.0.0, RabbitMQ.Client 7.3.0, Microsoft.Extensions.* 10.0.15.

## Decisions

- `.env` keys are flat upper-case names; each options class reads its keys once at startup (`FromConfiguration`) and fails fast naming the missing variable. Options are registered as singletons.
- `SQL_CONNECTION_STRING` interpolates `${MSSQL_SA_PASSWORD}`, so the SA password lives in one place.
- `/health` is mapped with `MapHealthChecks` (not a controller) and is the only anonymous endpoint besides login, register and reset; Docker and the reviewer need it without a token. Phase 0 checks SQL Server reachability; phase 1 switches to the DbContext.
- `eTeren.ML.Trainer` is created in phase 2 together with its real code, to avoid an empty console app.
- API container runs in Production (no stack traces); Swagger is enabled in all environments for the reviewer. API is plain HTTP, host port 5000 -> container 8080.
- Microsoft.AspNetCore.OpenApi removed (conflicts with Swashbuckle 11); Swagger UI comes from Swashbuckle.
- Logging: built-in console logger, single line, UTC timestamps, configured in appsettings.json (no secrets there).
- Docker build context is the repo root (Worker will need `models/` in phase 2).
- Options classes and their `.env` parsing live in eTeren.Model because it is the only project shared by API and Worker (both need RabbitMQ options).
- `.gitignore` ignores only the root `/data/` (ML training photos), not every `data` folder.

## Open issues

- Phase 1: `dotnet ef` runs on the host, where `.env` variables and the `sqlserver` host name do not exist; needs a design-time DbContext factory.

## Last session

- 2026-12-09: phase 0 done (solution, typed options from .env, Dockerfiles, compose with 5 services, health, logging, exception middleware; review fixes applied). Next: `/start-phase 1` (schema proposal for approval).
