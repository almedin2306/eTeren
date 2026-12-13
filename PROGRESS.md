# Progress

Claude updates this file at the end of every phase (`/end-phase`). Keep it short: it is loaded into every session.

## Current phase

Phase 5: Users and mobile shell. Not started.

## Phases

| # | Phase | Status |
| --- | --- | --- |
| 0 | Repository and Docker skeleton | Done |
| 1 | Database | Done |
| 2 | Messaging and ML proof | Done |
| 3 | Authentication | Done |
| 4 | Desktop shell, reference data, species | Done |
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
- Desktop packages: material_ui 1.13.0 (Flutter 3.50 deprecates `package:flutter/material.dart`; import `package:material_ui/material_ui.dart`), provider 6.1.6, http 1.7.0, lucide_icons_flutter 4.0.5, flutter_map 8.4.0, latlong2 0.10.1, file_picker 13.6.1, cached_network_image 4.1.1 with flutter_cache_manager 3.6.0, http_parser 4.1.3. Font Inter 4.1 is bundled (`assets/fonts`, OFL).
- Packages: Swashbuckle.AspNetCore 11.0.1, RabbitMQ.Client 7.3.0 (in Services), Microsoft.ML.Vision 6.0.0 + SciSharp.TensorFlow.Redist 2.11.4 (Worker, Trainer), Microsoft.Extensions.* 10.0.15, EF Core (SqlServer, Design, HealthChecks) 10.0.16, BCrypt.Net-Next 4.2.0, JwtBearer 10.0.16 (API), Microsoft.IdentityModel.JsonWebTokens 8.19.2 (Services), MailKit 5.1.0 (Worker). EF 11 is out but targets .NET 11, so EF stays on 10.x. `dotnet-ef` 10.0.16 is a local tool (`dotnet-tools.json` in the repo root; run `dotnet tool restore` once).

## Decisions

- `.env` keys are flat upper-case names; each options class reads its keys once at startup (`FromConfiguration`) and fails fast naming the missing variable. Options that services inject are registered as singletons. `SQL_CONNECTION_STRING` interpolates `${MSSQL_SA_PASSWORD}`, so the SA password lives in one place.
- `/health` is mapped with `MapHealthChecks` (not a controller) and is the only anonymous endpoint besides login, register and reset; Docker and the reviewer need it without a token. It checks the database through the DbContext.
- API container runs in Production (no stack traces); Swagger is enabled in all environments for the reviewer. API is plain HTTP, host port 5000 -> container 8080. Microsoft.AspNetCore.OpenApi removed (conflicts with Swashbuckle 11); Swagger UI comes from Swashbuckle.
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
- Phase 2 "Done when" was shown with a temporary `POST /dev/species-prediction` (removed): the prediction is visible in the Worker log; the real flow (database, SignalR, polling) is phase 11.
- Auth: one session = one `RefreshToken` row; its id is the `sid` claim and `SessionValidator` checks it (not revoked, not expired, user active) on every request. Refresh replaces the hash in the same row with one conditional UPDATE. Roles are in the access token, so changing a user's roles (phase 5, 12) must revoke their sessions.
- `/api/auth/refresh` is `[Authorize]` with the `ExpiredAccessToken` scheme (everything checked except the expiry), so `[AllowAnonymous]` stays on login, register and password reset only. The client sends the old access token in the header and the refresh token in the body.
- The session check is one query per request and is not cached: SPEC 3 wants a logged-out or deactivated user refused at once, and it is one `EXISTS` on a primary key.
- The publisher gives up after 5 s and throws `ServiceUnavailableException` (503); consumers keep waiting. `forgot-password` checks the broker before the user lookup, so an outage does not show who has an account. Passwords are limited to 72 bytes (BCrypt ignores the rest).
- A fallback policy requires login on every endpoint without an attribute. `CurrentUserService` is in the API project because the Worker references Services and its container has no ASP.NET Core runtime.
- `ErrorResponse.Errors` holds field errors (camelCase field -> messages). Added `ValidationException(field, message)` for service checks that belong to a field and `UnauthorizedException` (401).
- New passwords: 8 to 50 characters with a letter and a digit (login does not check this, so `test` works). Reset code: 8 random characters, BCrypt hash, 15 minutes, one new code per 60 s, only the newest counts; a reset revokes all sessions. Refresh tokens are 256 random bits stored as SHA-256.
- `EmailRequested` hides its body in `ToString()` because consumers log failed messages. MailKit 5.1.0 sends through `SmtpSendRequest`. `Microsoft.Bcl.Cryptography` 10.0.16 is pinned in Services (the transitive 10.0.2 is vulnerable).
- Phase 5: anonymous read-only `GET /api/auth/register/cities` (search, paging) for the register form. CORS is decided in phase 15 (no client runs in a browser).
- Phase 4, CRUD: `CrudService` -> `ReferenceService` -> `SimpleReferenceService` or `ChildReferenceService`; a service per table gives only names, mapping and usages. `GET /{id}` returns `DetailsResponse` with `DeleteBlockedReason`; lists are newest first (`sortBy=Name` for dropdowns). The list action parameter must not be called `search` (the binder would treat `?search=` as a prefix and skip the filters).
- Phase 4, species: list rows and details are different types (the description is only in the details), so `CrudService` has a separate `TDetails`. Admin and Researcher add, change and delete species. A species is in use when an observation, identification, AI suggestion or AI model points to it. The observation count includes every status.
- Phase 4, images: JPG or PNG up to 10 MB, checked by MIME type and first bytes (`ImageFormat`), at most 10 per species, optional. The first upload becomes main; deleting the main one promotes the oldest. Changes to the images of one species lock its row (`UPDLOCK`), so parallel uploads cannot break these rules. Files get random names; a file is deleted after its row. Images are read by id from `/api/species/{id}/images/{imageId}` with a token, cached for an hour and checked by ETag.
- Phase 4, roles: reference data are read by every logged-in user and changed by Admin; a researcher may also add a genus (the species form needs it). Roles on an overridden action add to the inherited ones, so `GeneraController` has its own write actions.
- Phase 4, cache: `ReferenceCache` keeps list pages in `IMemoryCache` (10 minutes, 1000 entries); one version number for all reference tables is part of the key and grows with every change. Every other user of `IMemoryCache` must set `Size`.
- Phase 4, desktop client: `ApiClient` is the only class that calls the API. Requests that get a 401 together wait for one refresh (the refresh token changes with every use) and are sent again; a refused refresh returns to the login screen, a failed one does not. Tokens are only in memory. A login without the Admin or Researcher role is refused and its session closed on the server.
- Phase 4, desktop forms and navigation: every form uses the `FormSubmission` mixin (checks, double click, server messages under their fields) and `Validators` with the same rules as the API. `AppSection` lists the sidebar screens and who sees them. `MaterialApp` gets a new key per user, so dialogs close when the session ends. Smallest window 1200 x 720. Widget tests load Inter (`flutter_test_config.dart`), because the default test font is much wider.
- Phase 4, reference data screen: one screen and one form for all 12 tables, described by the `ReferenceTable` enum. `PagedListController` + `PagedListCard` are the list of every desktop screen (search after 350 ms, only the newest answer counts, new row at the top). Locations are picked in `LocationField` (map preview and a picker dialog). Map tiles and the client name sent to OpenStreetMap (`ba.eteren.desktop`, approved) are in `AppConfig`.
- Phase 4, species catalogue: the four taxonomy tables are read together (`Taxonomy`), so filters and dropdowns narrow each other without requests. Image changes (`SpeciesImagesEditor`) are sent only on Save: species, deleted images, new images, primary; after a failure the panel stays open and Save sends the rest. Images are read through `ApiClient` (`ApiImageCache`), so an expired token is renewed for them too. A list narrower than 680 px hides the Family column. `UnsavedChanges` is shared by the panel, the sidebar and the logout, so every way out of a changed form asks first, and none works while the form is being saved. Forms are read-only during a request (`FormLock`), also while picked images are read; afterwards the focus returns to the field.
- Phase 4, species seed: 35 species (6 sensitive) and 44 iNaturalist photos (CC0, CC BY, CC BY-NC; authors in the README), each checked by eye, at most 800 px, without EXIF. `SpeciesSeeder` runs only while the catalogue is empty and copies `Seed/Images` to the shared volume. The files are part of the Database project, so the Worker image carries them too (6 MB, accepted).
- Phase 4, approved deviations: the desktop sidebar is light as in the mockups (SPEC 11 says dark green); the "Search eTeren..." field from the mockups is left out (not in PRIJAVA); category, subcategory and family are dropdowns that narrow the genus (PRIJAVA), only `GenusId` is saved.

## Open issues

- Transitional, by design: the prediction consumer has no producer until phase 11.
- Phase 5: decide whether the observation count in the mobile catalogue includes every status, as it does on the desktop.
- Blocked deletes of habitats, sexes, life stages, observation methods and trip difficulties can be seen in the app only when observations (phase 7) and trips (phase 9) exist; in phase 4 they were checked through the API with temporary rows.

## Last session

- 2026-12-13: phase 4 done (generic CRUD, 12 reference tables, species with images and seed on the API; Flutter desktop with login, password reset, sidebar, reference data, species catalogue with the genus modal; 32 desktop tests; manual test in `docs/TEST_PHASE_4.md`; two review rounds, all findings fixed except the repeated write actions of `GeneraController` and `SpeciesController`, kept because their roles differ). Next: `/start-phase 5` (user management, profile in both apps, mobile register, login, reset, bottom navigation, API client with 401 handling, mobile species catalogue and details). Changing a user's roles must revoke their sessions.
