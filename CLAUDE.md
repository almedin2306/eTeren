# eTeren

Field-biology app for Bosnia and Herzegovina: observations with photos and GPS, field sessions, community identification and researcher verification, field trips with registrations, post wall, heat map, statistics, and species recognition from a photo (ML.NET image classification). Seminar project for Razvoj softvera II (FIT Mostar), built by one student who must defend every line of it.

## Source of truth

- `docs/PRIJAVA.md`: the approved project application. It is a contract: implement everything in it and nothing that is not in it.
- `docs/SPEC.md`: full technical specification (data model, business rules, screens, ML, phases, checklist). Read the sections you need before starting work.
- `docs/RSII_UPUTE.md`: the course rules. A project that breaks any of them is rejected.
- `docs/mockups/`: the 18 mockups. Every screen must match its mockup.
- `PROGRESS.md`: current phase, what is done, open issues, decisions. Imported below.

If these disagree, PRIJAVA wins over SPEC. Tell me about any conflict instead of choosing silently.

@PROGRESS.md

## How we work

- One phase at a time, in the order of SPEC section 13. Never start the next phase until I confirm the current one passes its "Done when" check.
- Start a phase with `/start-phase N`, review with `/check-phase`, close with `/end-phase`.
- Plan first: list files and steps, wait for my OK, then implement. Small steps; after each one say what to run and what I should see.
- Complete files only. No TODOs, no `NotImplementedException`, no commented-out code, no template leftovers, no unused code, no buttons without a working action.
- Before saying something works, build it and run it (`dotnet build`, `flutter analyze`, the relevant test or request). Report the real output, not an expectation.
- If a detail is missing, pick the simplest option that follows the course rules, state the assumption in one line, record it in PROGRESS.md under Decisions.
- Talk to me in Bosnian. Code, UI text, comments and commit messages in English.
- After each phase, explain in a few sentences the concepts I must be able to explain at the defence.

## Repository layout

```
docker-compose.yml   .env (git-ignored)   .env-tajne.zip   README.md   recommender-dokumentacija.md
backend/eTeren.API  eTeren.Services  eTeren.Model  eTeren.Database  eTeren.Worker  eTeren.ML.Trainer
models/              trained model + metrics.json (committed)
ui/eteren_desktop    Flutter Windows (Admin, Researcher)
ui/eteren_mobile     Flutter Android (User, Researcher)
docs/                specification, application, rules, mockups
```

## Commands (Windows, PowerShell, from repo root)

- Start everything: `docker compose up --build`
- API Swagger: http://localhost:5000/swagger
- New migration: `dotnet ef migrations add <Name> -p backend/eTeren.Database -s backend/eTeren.API`
- Desktop: `cd ui/eteren_desktop; flutter run -d windows --dart-define=API_BASE_URL=http://localhost:5000`
- Mobile (emulator running): `cd ui/eteren_mobile; flutter run --dart-define=API_BASE_URL=http://10.0.2.2:5000`
- Checks: `dotnet build backend/eTeren.sln`, `flutter analyze` in each app

## Non-negotiable rules (short form, details in SPEC 3 and 11)

- Config only in `.env`, never hard-coded, never in `appsettings.json`. Flutter reads `String.fromEnvironment('API_BASE_URL')`.
- Database name `220250`. Reference data are FKs to their own tables. Status changes instead of hard deletes for business records.
- Controller -> service -> DbContext. Controllers return DTOs. Custom exceptions + one middleware. Enums and a static `Roles` class, no magic numbers or strings.
- Every list endpoint: search or filters + pagination, max page size 100.
- `[Authorize]` everywhere except login, register, password reset. Current user id only from the token.
- Validation messages under the field, stating the expected format. Confirmation dialog for irreversible actions. Disabled actions explain why. No ids on screen.
- The Worker is a separate container doing real work through RabbitMQ.

## Mockup map

| Phase | Mockups |
| --- | --- |
| 4 | d5-species |
| 5 | m05-species |
| 7 | m01-diary, m02-sessions, m03-new-observation |
| 8 | d2-review, m04-detail |
| 9 | d3-trips, d4-trip-form, m07-trips, m08-registrations |
| 11 | d7-ai-model, m03b-ai |
| 12 | m06-feed |
| 13 | d1-dashboard, m09-heatmap, m10-stats |
| 14 | d6-reports |

Open a mockup with the Read tool before building its screen. Visual tokens (colours, font, status chips) are under "Visual design" at the end of SPEC section 11.
