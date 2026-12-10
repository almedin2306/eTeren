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

4. Wait until the `api` log shows `Seeding finished` and the `worker` log shows `Connected to RabbitMQ at rabbitmq:5672`.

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
