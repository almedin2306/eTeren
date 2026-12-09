# eTeren – Development Prompt v2

This is the full specification of eTeren. It is based on the project application (`docs/PRIJAVA.md`, the contract) and the RS II seminar rules (`docs/RSII_UPUTE.md`). When this file and the application disagree, the application wins; tell me about the conflict.

## 1. How to work with me

You are a senior .NET and Flutter engineer helping one student build **eTeren** from an empty repository. I must defend this project in person and will be asked to change the code live, so I need to understand everything you write.

- Work strictly phase by phase (section 13). Do not start a phase until I say the previous one passes its acceptance checks.
- At the start of each phase give me: the goal, the list of files you will create or change, and the order of steps. Then implement it step by step with complete files, not fragments.
- After each step tell me exactly what to run and what I should see. After each phase give me a short explanation of the key concepts I should be able to explain at the defence.
- The application (prijava) is a contract. Implement every listed feature and nothing that is not listed. If you think something should be added or changed, ask me first.
- When a detail is not specified here, pick the simplest option that satisfies the rules in sections 3 and 11, state your assumption in one line, and continue.
- Never leave TODOs, `NotImplementedException`, commented-out code, template leftovers or unused code. Every button on screen must work.
- Keep `PROGRESS.md` in the repo root up to date: finished phases, open issues, decisions made. Update it at the end of every phase so a new session can continue from it.
- All UI text, code, comments and commit messages are in English. Talk to me in Bosnian if I write in Bosnian.

**Mockups.** The 18 mockup images from the application are in `docs/mockups/` (`d1` to `d7` desktop, `m01` to `m10` mobile; the phase map is in `CLAUDE.md`). Before building any screen, open its mockup with the Read tool and match its layout, content and labels. Do not invent a different layout.

## 2. Project overview

eTeren is an application for recording field observations of plants and animals in Bosnia and Herzegovina. A user records an observation with location, photos and basic attributes of the individual, and groups the observations of one outing into a field session. The community and researchers help identify and verify the species. The system also organises field trips with participant registrations, has a post wall, a heat map of observations, personal statistics, and suggests a species from a photo using an image classification model.

**Vocabulary (use these names everywhere):**

| Term | Meaning |
| --- | --- |
| Observation | One record of a species seen at a place and time |
| Identification | A species proposed for an observation by a user or accepted from the model |
| Field session | A user's personal outing (start, end, notes); observations attach to the active one |
| Field trip | An organised event created by a researcher or admin, with capacity and registrations |
| Registration | A user's application to join a field trip |
| Species prediction | The model's top-3 suggestion for one photo |

**Roles:**

| Role | Uses | Can do |
| --- | --- | --- |
| Admin | Desktop | Everything on desktop, including users, roles, reference data, moderation |
| Researcher | Desktop and mobile | Verify observations, manage own field trips and their registrations, species catalogue, model overview, reports; everything a User can do on mobile |
| User | Mobile | Record observations and sessions, identify, post, comment, register for trips, export, statistics |

Desktop login is refused for the User role with a clear message. A user becomes a Researcher when an admin approves their occupation or title verification request.

**Out of scope (do not build):** recommender system, sound recognition, chat, groups, payments, offline mode.

## 3. Hard requirements from the course rules

These come from the RS II rules and decide whether the project is accepted. Treat each as non-negotiable.

**Architecture and Docker**

- Two separate services: the main REST API and a helper Worker in its own project and container. The Worker consumes RabbitMQ messages and does real work (section 10). A `BackgroundService` inside the API or Hangfire does not count as the second service.
- `docker-compose.yml` defines API, Worker, RabbitMQ and SQL Server, all networked and working after `docker compose up`. Image tags are pinned to explicit versions, never `latest`.
- The reviewer must run everything without changing code, ports, links or connection strings.
- Use plain HTTP for the API, not HTTPS.

The API and the Worker share one Docker volume for uploaded and generated files and use the same database. SQL Server, RabbitMQ and file data use named volumes, and the API waits for the database and RabbitMQ to be ready before it migrates and seeds.

**Configuration**

- All configuration lives in one `.env` file: connection string, JWT key, RabbitMQ host, port and user, SMTP host, port, user, password and SSL flag, file storage path, ML settings. Nothing is hard-coded and nothing secret is in `appsettings.json`.
- Read environment variables once at startup into typed options classes.
- Flutter apps read the API address from `String.fromEnvironment('API_BASE_URL')`, set with `--dart-define`. Defaults: `http://localhost:5000` for desktop, `http://10.0.2.2:5000` for Android.
- The repo contains `.env-tajne.zip` (password `fit`) next to where `.env` belongs. `.env` itself is in `.gitignore`.

**Database**

- SQL Server, database name `220250`. EF Core Code First with migrations.
- At least 10 main tables besides reference tables. All foreign keys defined in EF configuration. Required UI fields are NOT NULL.
- Reference data are foreign keys to their own tables, never strings. Entities, DTOs and requests use the same shape (`CityId` everywhere, not `City` in one place).
- Deleting a record that other records use is blocked with a clear message. Business records change status instead of being hard deleted.
- Seed data covers every screen with enough records, including images, and uses one password hash format.

**API**

- JWT authentication with signature validation. `[Authorize]` on every controller. `[AllowAnonymous]` only on login, register and password reset. Role-based authorisation on admin and researcher endpoints, role names from one static class.
- The current user's id always comes from the token, never from route or body. Users change only their own data; admins may change others'.
- Register never accepts a role from the client. Logout invalidates the token on the server: access tokens are short-lived and carry a session id that is checked on each request, so a logged-out or deactivated user is refused immediately.
- Every list endpoint has filtering or search and pagination with a maximum page size of 100. No endpoint returns everything. List endpoints return no large blobs.
- Server-side validation of all input. File upload checks MIME type and magic bytes, and upload and download check authorisation and ownership.
- Errors are logged with `ILogger<T>` with enough detail to reproduce; the client gets a standard error body and never a stack trace.

**Submission**

- Public GitHub repo with a correct `.gitignore` and a `README.md` with run steps and credentials (section 12).
- `recommender-dokumentacija.md` in the repo root. In this project it documents the image classification module that replaces the recommender (section 9).
- Android APK and Windows release build are delivered in one ZIP through an immutable GitHub Release, not committed to the repo.

## 4. Tech stack and solution structure

Use the latest stable versions at the time of development and tell me which versions you chose.

| Part | Choice |
| --- | --- |
| Backend | C#, ASP.NET Core Web API on the current .NET LTS, EF Core, SQL Server |
| Messaging | RabbitMQ with the official `RabbitMQ.Client`, one shared connection, `AsyncEventingBasicConsumer` |
| Real time | SignalR hub for notifications |
| Auth | JWT access token plus refresh token stored in the database; passwords hashed with BCrypt or PBKDF2 |
| Machine learning | ML.NET Image Classification API (`Microsoft.ML.Vision`, MobileNet V2, TensorFlow native runtime) |
| PDF | QuestPDF, generated on the server |
| E-mail | SMTP through MailKit, sent by the Worker; `smtp4dev` container in docker-compose as the default inbox so the reviewer needs no real mail account |
| Clients | Flutter: Windows desktop app and Android mobile app, `provider` for state, `http` or `dio` for calls |
| Maps | `flutter_map` with OpenStreetMap tiles (no API key), `flutter_map_heatmap`, `geolocator` |
| Charts | `fl_chart` |
| Files | Images and generated files on a Docker volume; the database stores relative paths; served through authorised endpoints by URL, not base64 |

Other Flutter packages: `signalr_netcore`, `image_picker`, `file_picker`, `printing` (PDF preview and print on Windows), `cached_network_image`, `intl`. Dates are stored in UTC and shown in the device's local time. If a package is unmaintained or does not support Windows or Android, tell me and propose a replacement before using it.

**Repository layout:**

```
eTeren/
  docker-compose.yml
  .env-tajne.zip
  README.md
  recommender-dokumentacija.md
  PROGRESS.md
  backend/
    eTeren.API/            controllers, hubs, filters, Program.cs, Dockerfile
    eTeren.Services/       business logic, state machines, validators
    eTeren.Model/          DTOs, requests, search objects, enums, constants, message contracts
    eTeren.Database/       entities, DbContext, EF configurations, migrations, seed
    eTeren.Worker/         RabbitMQ consumers, Dockerfile
    eTeren.ML.Trainer/     console app that trains and evaluates the model (not a container)
  models/                  trained model file and its metrics JSON, committed
  ui/
    eteren_desktop/
    eteren_mobile/
```

**Backend rules:** controller calls service, service uses the shared scoped `DbContext`. Controllers hold no business logic and never touch `DbContext`. Controllers return DTOs, never entities and never `dynamic`. Generic base service and controller for CRUD with search objects, as in the course project. Custom exceptions (`BusinessException`, `NotFoundException`, `ForbiddenException`) mapped to HTTP statuses by one middleware. Several `SaveChangesAsync` calls in one operation run inside an explicit transaction. Async all the way, `DateTime.UtcNow` everywhere, `IMemoryCache` for reference data, no N+1 queries, aggregates as single `GroupBy` queries.

## 5. Data model

Propose the full schema in phase 1 from this list and wait for my approval before writing migrations. Every table has `Id`, and main tables have `CreatedAt` in UTC. Do not add tables without a clear purpose.

**Main tables**

| Table | Key fields and notes |
| --- | --- |
| User | First name, last name, username, e-mail, phone, password hash, profile image, city, occupation, `IsVerifiedResearcher`, `IsActive` |
| RefreshToken | User, token hash, expiry, revoked at. Used for logout invalidation |
| PasswordResetToken | User, code hash, expiry, used at |
| Species | Scientific name, common name, genus, description, `IsSensitive`. Category, subcategory and family come through genus and are shown read-only |
| SpeciesImage | Species, path, `IsMain` (exactly one main image per species) |
| Observation | Owner, species (nullable = unknown), subcategory, observed at, latitude, longitude, accuracy in metres, city (nullable), count, sex, life stage, observation method, habitat, notes, `IsPublic`, `HideExactLocation`, field session (nullable), status, verified by, verified at, rejection reason |
| ObservationPhoto | Observation, path, order. Maximum five per observation |
| Identification | Observation, user, species, comment, `Source` (User or Model), species prediction (nullable), created at. One active identification per user per observation |
| FieldSession | User, started at, ended at (null = active), place name, notes on conditions, linked field trip (nullable) |
| FieldTrip | Title, description, organiser, city, meeting point latitude and longitude, start, end, registration deadline, capacity, difficulty, image, status, cancellation reason |
| FieldTripRegistration | Trip, user, note, status, decided by, decided at, rejection reason, cancelled at, `Attended` (nullable). Unique on trip and user for active registrations |
| Post | Author, text, subcategory (nullable), linked observation (nullable), `IsHidden`, hidden by, hidden reason |
| PostImage | Post, path |
| Comment | Post, author, text, `IsHidden`, hidden by, hidden reason |
| Notification | Recipient, type, title, text, created at, `IsRead`, related entity type and id for navigation |
| VerificationRequest | User, requested occupation, title text, proof file path, status, decided by, decided at, rejection reason |
| MlModel | Version, architecture, trained at, class count, training image count, top-1 accuracy, top-3 accuracy, file name, `IsActive` |
| MlModelClass | Model, species, test image count, per-class accuracy, most confused with (species, nullable) |
| SpeciesPrediction | Image path, requesting user, observation (nullable, set when the observation is saved), model, status, three candidates (species and probability each, stored as three child rows in SpeciesPredictionCandidate), accepted species (nullable), `MatchedVerified` (nullable, set at verification) |
| ExportJob | User, filter snapshot, status, file path, created at, finished at |
| GeneratedReport | Type, parameters, created by, file path, created at |

**Reference tables (all need CRUD screens on desktop):** Country, City, Category, Subcategory, Family, Genus, Habitat, Sex, LifeStage, ObservationMethod, Occupation, TripDifficulty. Plus Role, UserRole and the join table FieldTripSubcategory (target subcategories of a trip).

Taxonomy chain: Category (Plants, Animals) -> Subcategory (for example Insects, Birds) -> Family -> Genus -> Species.

**Enums in code, never magic numbers:** `ObservationStatus`, `FieldTripStatus`, `RegistrationStatus`, `VerificationRequestStatus`, `JobStatus`, `IdentificationSource`, `NotificationType`, `ReportType`. Role names in a static `Roles` class.

## 6. Business rules and state machines

Each status has one central state machine class in the service layer that lists the allowed transitions and throws `BusinessException` for anything else. No status logic in controllers. Every decision stores who made it and when.

| Entity | Transitions |
| --- | --- |
| Field trip | Draft -> Published -> Completed. Draft or Published -> Cancelled (reason required) |
| Registration | Pending -> Confirmed or Rejected (reason required). Pending or Confirmed -> Cancelled. Confirmed -> Completed when the trip is completed |
| Observation | Pending -> Verified or Rejected (reason required). A researcher may also change the species while verifying |
| Verification request | Pending -> Approved or Rejected (reason required) |
| Export job, species prediction | Queued -> Processing -> Ready or Failed |

**Field trips and registrations**

- A researcher manages only their own trips; an admin manages all.
- Registration deadline must be before the start; start before end; capacity 1 to 100. Only Published trips appear in the mobile app.
- A user can register only before the deadline, only once per trip, and not for a full trip (shown as "Full").
- Confirming is refused on the server when confirmed registrations would exceed capacity, or when the user already has a confirmed registration on a trip that overlaps in time.
- A user can cancel a pending or confirmed registration before the trip starts, after a confirmation dialog. The organiser can cancel the whole trip with a reason; every registered user is notified and their registrations become Cancelled.
- "Mark as completed" is disabled until the trip's end time, with the reason shown. Completing a trip moves confirmed registrations to Completed and rejects registrations that are still pending, with an automatic reason. Attendance is recorded per confirmed participant.
- A field session may be linked to a trip the user is confirmed on, so the trip report can list observations recorded on the trip.

**Observations and identification**

- An observation with a species creates the owner's identification automatically. "Unknown" creates none and the observation waits for the community.
- Users cannot agree with themselves. One active identification per user per observation; a new one replaces the old.
- An observation becomes Verified when two identifications from different users name the same species, or when a researcher verifies it. The detail screen shows how many more agreements are needed.
- Accepting a model suggestion creates the owner's identification with `Source = Model`. A model suggestion alone never verifies anything.
- When an observation is verified, every species prediction for its photos gets `MatchedVerified` set by comparing the top suggestion with the verified species.
- A user can have only one active field session; the start time is stored on the server. A new observation attaches to the active session automatically.
- Editing and deleting an observation is allowed for its owner while it is Pending. Deleting removes its photos and identifications in the correct order.

**Location privacy**

- For sensitive species, and for observations with `HideExactLocation`, everyone except the owner, researchers and admins receives coordinates rounded to a grid of about 10 km. Rounding happens on the server in the DTO mapping, including the heat map and CSV of other users' data.
- Private observations (`IsPublic = false`) are visible only to the owner, researchers and admins.

**Users and moderation**

- Deactivated users cannot log in and their tokens are revoked. Admin edits a user without entering the old password; a user changing their own password must confirm the old one.
- Approving a verification request sets the occupation, `IsVerifiedResearcher` and adds the Researcher role in one transaction.
- Hidden posts and comments stay in the database, disappear from mobile, and the author is notified with the reason.
- Species, reference rows and users that are in use cannot be deleted; the delete action is disabled or returns a clear reason.

## 7. Desktop application (Admin and Researcher)

Layout: left sidebar navigation, header with notifications bell and profile, content area. Green as the primary colour, light background, icons next to labels. Every list has search, filters and pagination. The implemented screens must match the mockups in the application.

1. **Login.** Username and password; refuses the User role. Password reset link.
2. **Dashboard.** Four indicators: observations this month, observations waiting for verification, pending trip registrations, active users. Bar chart of observations per month for the last 12 months. Distribution by subcategory for the current year. List of observations waiting for verification that opens the review screen. List of upcoming trips with date and occupancy.
3. **Observation review (master-detail).** Left: list with search by species or observer and filters for status, subcategory, period and "with photo only", sorted by observation date. Right: photos, map location, attributes, the model's suggestion with confidence and whether the observer accepted it, and the list of identifications. Actions: Verify, Change species, Reject with a required reason. The owner is notified.
4. **Field trips.** Left: list with date, status and occupancy, search and status filter. Right: details of the selected trip and the table of registrations showing each participant's occupation and note, with Confirm and Reject (reason) actions. After the trip: attendance checkboxes. Actions: Publish, Cancel with reason, Mark as completed.
5. **Field trip form (dialog).** Title, date, start and end time, registration deadline, capacity, difficulty, city, target subcategories, meeting point picked on a map, description, image. Save as draft or Publish.
6. **Species catalogue.** Table with image, scientific and common name, family, number of observations. Add and edit in a side panel; genus chosen from a dropdown, with a "+" button that adds a missing genus in a modal without leaving the form. Several images, one marked as main. Sensitive species switch. Delete disabled with a reason when the species is used.
7. **AI recognition (model overview).** Active model: version, architecture, training date, number of species, number of training images. Top-1 and top-3 accuracy on the test set. Table of accuracy per species with low values highlighted, and a note on the most confused pairs. List of recent predictions comparing the model's suggestion with the later verified species. Share of accepted suggestions and agreement percentage with verified species. Read-only.
8. **Users (Admin).** Search, edit data, assign roles, deactivate and reactivate. Password change only through an optional "Change password" section.
9. **Verification requests (Admin).** List with status filter, proof preview, Approve or Reject with reason.
10. **Moderation.** Posts and comments with search and a filter for hidden content; Hide with reason, Unhide.
11. **Reference data (Admin).** One screen with a selector for the table, each with list, search, add, edit and delete: countries, cities, categories, subcategories, families, genera, habitats, sexes, life stages, observation methods, occupations, trip difficulties. Parent entities are chosen from dropdowns.
12. **Reports.** Choose a report type and parameters, required period. Preview the PDF in the app, download it and print it. List of earlier generated reports below.
13. **Notifications.** Bell with unread count, live through SignalR, for new trip registrations and new verification requests. Mark one or all as read.
14. **Profile.** Edit own data and image, change password with old password confirmation, logout.

## 8. Mobile application (User and Researcher)

Bottom navigation with five tabs: **Feed**, **Diary**, **Species**, **Map**, **Trips**. Profile, statistics and notifications open from the header. Every pushed screen has a Back button.

1. **Register, login, password reset.** Registration: first and last name, username, e-mail, phone, city from a dropdown, password and confirmation. Reset: e-mail -> code sent by e-mail -> new password.
2. **Diary, Observations tab.** Own observations grouped by week, each with image, species, status, place and date. Quick status chips; other filters (category, subcategory, period, field session, with photo only) in a bottom sheet with Reset and Show. Search, CSV export and a "New observation" button.
3. **Diary, Sessions tab.** Start and end a field session. While active: duration, place, linked trip, number of observations and species. Earlier sessions listed with date, duration and counts. Session details: map of observations, times, notes on conditions, statistics and the list of observations.
4. **New and edit observation.** Up to five photos from camera or gallery. Location from GPS or picked on a map, with accuracy shown; no typed coordinates. Date and time pickers. Category and subcategory dropdowns, species search in the catalogue or "Unknown". Count with + and - buttons. Sex, life stage, observation method, habitat from dropdowns. Notes. Switches for public and for hiding the exact location.
5. **Species recognition.** Button "Identify species from photo" on the form after a photo is added. Shows a loading state, then three suggestions, each with species name, reference image from the catalogue and confidence percentage. "Use species" writes the chosen species into the form; "None of these" leaves it Unknown for the community. Low confidence shows a notice recommending community help. A note says suggestions are available only for supported species.
6. **Observation details (master-detail).** Photos, date, small map, attributes, field session, verification status with the number of agreements still needed, list of identifications with each user's occupation. On another user's observation: Agree, or suggest another species with a comment in a bottom sheet.
7. **Species catalogue and details.** Grid with image, name and observation count, search and filters for category, subcategory and family, badge for sensitive species. Details: taxonomy, counts of observations, verified observations and observers, description, map of records, recent observations.
8. **Feed.** Posts newest first, filter by category and subcategory. Author shown with occupation and verified badge. New post with text, images, subcategory and an optional linked observation. Post details with comments and a comment field.
9. **Trips.** Upcoming trips with date, title, time, place, difficulty, subcategory and free places; search and filters. Details: organiser with occupation, schedule, meeting point on a map, difficulty, deadline, occupancy. Register with an optional note.
10. **My registrations.** History with statuses, newest first. Rejected shows the reason; cancelled trips show the organiser's reason. Cancel with a confirmation dialog. Completed trips show attendance and the number of observations recorded.
11. **Map.** Heat map of observations with species search and filters for subcategory, period and verified only; legend; layer switch and "my location" buttons. Bottom panel with the number of observations in view and the most frequent species, opening a list.
12. **My statistics.** Observations, species, field sessions and share of verified for week, month, year or all time. Chart of observations and species per month. Most frequent subcategories.
13. **Notifications.** Live list with unread highlighted, mark one or all as read; tapping opens the related trip, observation or export.
14. **Profile.** View and edit data and image, change password, request occupation or title verification with a proof file, logout.

## 9. Machine learning: species recognition from a photo

This module replaces the recommender and is what the professors will inspect most closely. It must work exactly as described in the application and be documented in `recommender-dokumentacija.md`.

**Method.** Image classification with a convolutional neural network and transfer learning: MobileNet V2 pre-trained on ImageNet extracts features and only the final classifier layer is retrained for the chosen species. Trained and used with the ML.NET Image Classification API. The model returns a probability per species; the three highest are shown.

**Scope.** The model is trained for a selected group of animal species (for example grasshoppers) for which enough photos exist, a few hundred per species. I will decide the final list of species after checking the data, so do not hard-code a number of classes or species names. All other species are identified without the model.

**Data and training (project `eTeren.ML.Trainer`, console app, run by me on my machine)**

1. A download script collects research-grade iNaturalist photos through GBIF or iNaturalist Open Data, only with licences that allow non-commercial use with attribution, into `data/<scientific name>/`. It writes an attribution file with photo author and licence. The data folder is not committed.
2. Unsuitable photos are removed by hand; the trainer resizes images to the network's input size.
3. Split: 70% training, 15% validation, 15% test, fixed random seed.
4. Train, then evaluate on the test set: top-1 accuracy, top-3 accuracy, accuracy per species and the confusion matrix.
5. Output to `models/`: the model file and `metrics.json` with version, architecture, training date, class list, image counts, all metrics and the most confused pair per class. Both are committed so the reviewer needs no training step.

On startup the API seeder reads `metrics.json` and creates or updates the `MlModel` and `MlModelClass` rows, matching classes to `Species` by scientific name. A species is "supported" when it is a class of the active model.

**Use in the application**

1. Mobile uploads the photo and calls `POST /species-predictions`. The API stores the photo, creates a `SpeciesPrediction` with status Queued, publishes a message to RabbitMQ and returns the prediction id.
2. The Worker loads the model once at startup, consumes the message, runs the model on the photo, stores the three candidates with probabilities and the model version, sets the status to Ready and publishes a "prediction ready" event.
3. The API pushes the result to the user through SignalR. The mobile app also polls `GET /species-predictions/{id}` as a fallback, with a timeout and a clear failure message.
4. The user accepts one suggestion (it becomes their identification with `Source = Model`) or chooses "None of these".
5. When a researcher verifies the observation, the system records whether the model's top suggestion matched. The desktop model screen calculates acceptance and agreement from these rows.

Recognition runs on the form before the observation exists, so the prediction keeps its own uploaded image. When the observation is saved, the app sends the prediction id; the API links the prediction to the new observation and reuses that image as one of its photos instead of uploading it twice. Predictions never linked to an observation are ignored in statistics.

**Reliability.** Each suggestion shows the confidence and a reference image. When the top probability is below `ML_LOW_CONFIDENCE_THRESHOLD` from `.env`, the result is marked as low confidence and community help is recommended. The threshold value is chosen after evaluation, not fixed in advance.

**Known risk, handle it first.** ML.NET image classification needs the TensorFlow native runtime, which must match the Linux container: use a Debian-based .NET image, not Alpine, and the matching `SciSharp.TensorFlow.Redist` package. Phase 2 proves end-to-end inference inside Docker with a tiny throwaway model before anything else depends on it. If that cannot be made to work, stop and tell me the alternatives instead of silently changing the approach.

## 10. Worker, notifications, reports and export

**Worker tasks (all real work, triggered by RabbitMQ messages from the API):**

| Message | Worker does |
| --- | --- |
| Species prediction requested | Runs the model on the photo and stores the result (section 9) |
| CSV export requested | Builds the CSV of the user's observations for the given filters, saves the file, marks the job Ready |
| E-mail requested | Sends e-mail over SMTP: password reset code, registration confirmed or rejected, trip cancelled |

Message contracts are shared classes in `eTeren.Model`. The Worker retries a failed message with exponential backoff (1 s, 2 s, 4 s, 8 s), then marks the job Failed and logs the reason. No empty catch blocks. When a job finishes, the Worker publishes a completion event; a hosted consumer in the API creates the notification and pushes it through SignalR.

**Notifications.** Fields: recipient, type, title, text, date and time, read or unread, link to the related record. Delivered live through an authorised SignalR hub where each user joins only their own group. Lists refresh automatically, never by a manual refresh button. Events:

| Event | Recipient |
| --- | --- |
| New identification on my observation | Observation owner |
| Observation verified, species changed or rejected | Observation owner |
| Registration confirmed or rejected | Registered user |
| Trip cancelled | All registered users |
| New registration on my trip | Organiser |
| New verification request | Admins |
| Verification request approved or rejected | Requesting user |
| New comment on my post | Post author |
| Post or comment hidden | Author |
| CSV export ready or failed | Requesting user |

**PDF reports (desktop, generated on the server, stored as `GeneratedReport`):**

1. **Observations report.** Parameters: period (required), subcategory, species. Content: totals, chart of observations per month, most frequent species, most active observers.
2. **Field trip report.** Parameter: trip. Content: trip data, participants with registration status, attendance, observations recorded on the trip.

**CSV export (mobile).** Columns: date and time, scientific name, common name, category, subcategory, latitude, longitude, accuracy, place, count, sex, life stage, method, habitat, status, notes, field session. Downloaded through an authorised endpoint that checks ownership.

## 11. Validation, UI and code quality rules

Apply these to every screen and endpoint without being reminded.

**Forms and validation**

- Full validation on create and edit forms, on the client and again on the server. Required fields are marked with an asterisk.
- Error messages appear under the field, never inside it or in a dialog, and state the expected format or range, for example "Enter a number from 1 to 100." E-mail and phone have format validation.
- Backend validation messages are passed through to the user; no generic "Bad request" or "Success".
- Editing a user never requires a new password.
- After a successful save show a specific message. If the form stays open, clear it; if the flow returns to a list, the new record is at the top without a manual refresh.
- Do not open a form whose prerequisites are missing (for example a species form when no genus exists); explain why.

**Controls**

- Booleans use a checkbox or switch, dates use a date and time picker, values from the database use dropdowns filled from the API, coordinates are picked on a map.
- Never show database ids. Lists of entities that have an image show the image next to the name.
- A related record can be added in a modal without leaving the form where that makes sense (genus on the species form).
- Dialogs have a close "X" in the top right corner. Pushed screens have a Back button.
- Irreversible actions need a confirmation dialog. Unavailable actions are disabled and explain why.
- Status is always shown with both colour and text. Labels and values are aligned in two columns or one item per row. Images never take more than half of a form.
- Readable design: no harsh colours, no transparency that hurts legibility, no overlapping controls.

**Flutter code**

- A single API client handles the base URL, the token, HTTP 401 (refresh the token, otherwise go to login) and error parsing.
- Parallelise independent calls with `Future.wait`. Load images by URL with caching; no base64 decoding in `build`.
- Remove every widget that has no working function.

**Backend code**

- Everything in sections 3 and 4, plus: `IHttpContextAccessor` injected into a current-user service, `IHttpClientFactory` for any HTTP client, CORS and Swagger registered once with explicit origins, no duplicate registrations in `Program.cs`.
- Security values (reset codes, tokens) from `RandomNumberGenerator`; reset codes stored hashed with an expiry.
- Disposable objects in `using`. No `.Result`, `.Wait()` or `Thread.Sleep`.
- No development-only endpoints in the final code.

**Visual design (both apps, taken from the mockups)**

- One shared theme file per app; no colours or text styles written inline in screens.
- Font: Inter. Material 3 components. Rounded cards on a light surface, thin dividers, generous spacing.
- Primary green `#2E7D4F`, dark green `#1F5C3A` for the desktop sidebar and headings, primary container `#B9ECC9`, background `#F7FAF6`, cards `#FFFFFF`, text `#181D19`, secondary text `#414942`, border `#C9D1C7`.
- Status chips (text on tinted background): verified or confirmed green `#1D6A3F` on `#D0EDD9`, pending amber `#8A5300` on `#FCEBCB`, rejected or cancelled red `#B3261E` on `#F9DEDC`, completed blue `#245E9E` on `#DDEAF8`, draft grey `#545C55` on `#E6EAE5`.
- Icons from one set (Lucide or Material Symbols outlined), always next to a label.

## 12. Seed data and test accounts

Seeding runs automatically on first start through migrations and one runtime seeder, with a single password hash format. It is idempotent.

| Context | Username | Password | Role |
| --- | --- | --- | --- |
| Desktop | desktop | test | Admin |
| Mobile | mobile | test | User |
| Researcher | researcher | test | Researcher (desktop and mobile) |

Role names in the seed match the names used in `[Authorize(Roles = ...)]`.

Seed enough data that every screen, filter, chart and report shows something meaningful:

- All reference tables, with real Bosnian cities and a realistic taxonomy.
- Species with images, including every species the model supports and at least one sensitive species.
- Around ten more users with different occupations, some verified researchers.
- Observations spread over the last 12 months and across the country, in all statuses, with photos, identifications and some model predictions (accepted, not accepted, matched, mismatched).
- Field sessions, including one linked to a trip.
- Field trips in every status, with registrations in every status and recorded attendance on a completed trip.
- Posts with images and comments, one hidden.
- Verification requests in every status, read and unread notifications, one finished export.

Seed images are small files committed in the repo and copied to the storage volume on first start. Use only images whose licence allows it and list their sources in the README.

## 13. Development phases

Build in this order. Each phase ends with a working, committed state. The riskiest parts (Docker, RabbitMQ, ML runtime) come first on purpose.

| # | Phase | Build | Done when |
| --- | --- | --- | --- |
| 0 | Repository and Docker skeleton | Solution with all projects, `.env` loading into typed options, Dockerfiles, docker-compose with pinned SQL Server, RabbitMQ, smtp4dev, API and Worker, health endpoint, logging, exception middleware, `.gitignore` | `docker compose up` starts everything; Swagger opens on port 5000; Worker logs that it connected to RabbitMQ |
| 1 | Database | Schema proposal for my approval, entities, EF configurations, first migration, seeder for reference data, roles and the three test accounts | Database `220250` is created and seeded on first start; I can explain every table |
| 2 | Messaging and ML proof | Shared RabbitMQ connection, publisher, Worker consumer with retry; a tiny throwaway image model trained with the Trainer and loaded in the Worker container | A test message with an image returns a prediction from inside Docker; then the test endpoint is removed |
| 3 | Authentication | Register, login, refresh, logout with revocation, password reset by e-mail through the Worker, current-user service, role policies | All flows work in Swagger; the reset e-mail appears in smtp4dev; protected endpoints return 401 and 403 correctly |
| 4 | Desktop shell, reference data, species | Generic CRUD base, all reference endpoints, species with images; Flutter desktop login, layout, reference data screen, species catalogue with the genus modal | Every reference table has working CRUD with search, paging and blocked deletes; validation rules hold |
| 5 | Users and mobile shell | User management on desktop, profile on both apps; mobile register, login, reset, bottom navigation, API client with 401 handling, mobile species catalogue and species details | Admin can edit and deactivate users; mobile user can register, log in and edit their profile |
| 6 | Notifications | Notification table, SignalR hub with per-user groups, bell and list on both apps, mark as read | Seeded notifications show on both apps; one sent from a temporary development-only endpoint arrives live, then the endpoint is removed |
| 7 | Observations and field sessions | Observation CRUD with photo upload checks, privacy rounding, filters; sessions; mobile Diary, observation form, map picker, details | I can record an observation with photos during an active session and find it with every filter |
| 8 | Identification and verification | Identifications, agreement rule, observation state machine; mobile identify sheet; desktop review screen | Two matching identifications verify an observation; a researcher can verify, change species and reject with a reason; owners are notified |
| 9 | Field trips and registrations | Trip and registration state machines with capacity, deadline, overlap and duplicate checks, attendance; desktop trips screens; mobile Trips and My registrations; e-mails | Every allowed transition works and every forbidden one returns a clear message |
| 10 | CSV export | Export job, Worker task, download endpoint, mobile export flow | Export finishes in the background and the notification opens the file |
| 11 | Species recognition | Data download script, real training and evaluation, `metrics.json` import, prediction flow end to end, mobile recognition screen, desktop model screen, `recommender-dokumentacija.md` | A photo of a supported species returns three suggestions on the phone; desktop shows real metrics and agreement |
| 12 | Community | Feed, posts, comments, moderation, verification requests | A post with a linked observation can be created, commented and hidden; an approved request makes the user a researcher |
| 13 | Map, statistics, dashboard | Heat map endpoint with aggregation and privacy rounding, mobile Map, My statistics, desktop dashboard | Numbers on dashboard and statistics match the database for the seeded data |
| 14 | Reports | Both PDF reports, preview, download, print, history | Both reports generate from seeded data and print from the desktop app |
| 15 | Hardening and submission | Full seed, cleanup pass against section 11, README, release builds, test on a clean machine and a fresh emulator | Section 14 checklist passes completely |

For phases 4 to 14, always build in this order inside the phase: API and service with validation, then desktop screens, then mobile screens, then seed data for the feature, then a manual test script I can follow.

## 14. Final submission checklist

Go through this with me in phase 15 and fix everything that fails.

- [ ] Fresh clone, unzip `.env-tajne.zip`, `docker compose up`: everything starts with no manual step and the database is seeded.
- [ ] Every feature in sections 7 to 10 works and matches the application and its mockups.
- [ ] Desktop: `desktop / test` and `researcher / test` log in; `mobile / test` is refused on desktop and works on mobile.
- [ ] Every list has search and pagination; every reference table has full CRUD.
- [ ] Both PDF reports preview, download and print.
- [ ] Notifications arrive live for every event in section 10 and can be marked as read.
- [ ] Species recognition works from the Android emulator and the desktop model screen shows real metrics.
- [ ] Worker handles predictions, exports and e-mails and recovers from a failed message.
- [ ] No secrets or configuration in code or `appsettings.json`; API address comes from `--dart-define`.
- [ ] No template leftovers, dead code, commented-out code, unused imports, TODOs or non-working buttons.
- [ ] `README.md` has run steps, credentials, how to see e-mails, image and data sources, and matches the code.
- [ ] `recommender-dokumentacija.md` describes the algorithm, data, training, metrics and use of the model.
- [ ] `flutter clean` and `flutter build apk --release` with `10.0.2.2`; APK installed on a fresh AVD and tested.
- [ ] `flutter clean` and `flutter build windows --release` with `localhost`; the EXE from the Release folder tested.
- [ ] One ZIP (`fit-build-YYYY-MM-DD.zip`) with the APK and the Windows Release folder, uploaded to a draft GitHub Release with immutability enabled, checked, then published. No `.env` in the release.
- [ ] The exact release tag link and the `.env` ZIP password are submitted on DLWMS.
