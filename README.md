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

4. Wait until the `worker` log shows `Connected to RabbitMQ at rabbitmq:5672`.

## Services

| Service | Address |
| --- | --- |
| API (Swagger) | http://localhost:5000/swagger |
| API health | http://localhost:5000/health |
| RabbitMQ management | http://localhost:15672 (user and password from `.env`) |
| smtp4dev (e-mail inbox) | http://localhost:3000 |
| SQL Server | localhost,1433 (user `sa`, password from `.env`) |
