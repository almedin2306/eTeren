# eTeren

Field-biology application for Bosnia and Herzegovina: observations with photos and GPS, field sessions, community identification and researcher verification, field trips, post wall, heat map, statistics and species recognition from a photo.

## Requirements

- Docker Desktop (Linux containers)
- .NET SDK 10 (only for building outside Docker)

## Running

1. Clone the repository.
2. Extract `.env-tajne.zip` (password `fit`) into the repository root, so that `.env` sits next to `docker-compose.yml`.
3. From the repository root run:

   ```
   docker compose up --build
   ```

4. Wait until the `api` log shows `Seeding finished` and the `worker` log shows `Loaded species model` and `Listening on queue species-prediction-requested`.

On the first start the API creates the database `220250`, applies the migrations and seeds the reference data and the test accounts. Later starts apply only new migrations and add nothing twice.

## Test accounts

| Context | Username | Password | Role |
| --- | --- | --- | --- |
| Desktop | desktop | test | Admin |
| Mobile | mobile | test | User |
| Researcher | researcher | test | Researcher (desktop and mobile) |

## Services

| Service | Address |
| --- | --- |
| API (Swagger) | http://localhost:5000/swagger |
| API health | http://localhost:5000/health |
| RabbitMQ management | http://localhost:15672 (user and password from `.env`) |
| smtp4dev (e-mail inbox) | http://localhost:3000 |
| SQL Server | localhost,1433 (user `sa`, password from `.env`), database `220250` |

## Development

Adding a migration (from the repository root; no running database is needed):

```
dotnet tool restore
dotnet ef migrations add <Name> -p backend/eTeren.Database -s backend/eTeren.API
```

The API applies new migrations on its next start. To start again from an empty database run `docker compose down -v` (this also removes the RabbitMQ and smtp4dev data).

Training the species model (optional: the trained model is committed in `models/`, so the reviewer needs no training step). Put the photos in one folder per species, named by its scientific name, then run from the repository root:

```
dotnet run --project backend/eTeren.ML.Trainer -- data/proof models/species-model.zip
```

The trainer splits the photos 70/15/15 with a fixed seed, retrains the last layer of MobileNet V2 and prints the test accuracy. Rebuild the worker image afterwards (`docker compose up --build`).

## Data sources

The current model in `models/` is a small proof model for two grasshopper species (*Oedipoda caerulescens*, *Calliptamus italicus*), trained on 50 research-grade iNaturalist photos licensed CC BY, CC BY-NC or CC0. The photos are not committed. It will be replaced by the final model, with a full attribution list.
