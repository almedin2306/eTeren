# eTeren

Field-biology application for Bosnia and Herzegovina: observations with photos and GPS, field sessions, community identification and researcher verification, field trips, post wall, heat map, statistics and species recognition from a photo.

## Requirements

- Docker Desktop (Linux containers)
- .NET SDK 10 (only for building outside Docker)
- Flutter (only for running the desktop application from the source code)

## Running

1. Clone the repository.
2. Extract `.env-tajne.zip` (password `fit`) into the repository root, so that `.env` sits next to `docker-compose.yml`.
3. From the repository root run:

   ```
   docker compose up --build
   ```

4. Wait until the `api` log shows `Seeding finished` and the `worker` log shows `Loaded species model` and `Listening on queue email-requested`.

On the first start the API creates the database `220250`, applies the migrations and seeds the reference data, the test accounts and the species catalogue with photos. Later starts apply only new migrations and add nothing twice.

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

## Desktop application

For administrators and researchers. The API must be running first (see above).

Requirements for running it from the source code: Flutter 3.50 or newer, Visual Studio with the workload "Desktop development with C++", and Windows Developer Mode (`start ms-settings:developers`), which Flutter needs to link the plugins. A finished build needs none of this.

```
cd ui/eteren_desktop
flutter run -d windows --dart-define=API_BASE_URL=http://localhost:5000
```

Log in with `desktop` or `researcher` (password `test`). The account `mobile` is refused, because it has only the User role. An administrator sees the species catalogue and the reference data, a researcher only the species catalogue. The maps need an internet connection.

Checks: `flutter analyze` and `flutter test` in the same folder.

## Using the API in Swagger

1. `POST /api/auth/login` with a test account and copy `accessToken` from the response.
2. Click **Authorize**, paste the token (without the word `Bearer`) and confirm.
3. An access token is valid for 15 minutes. To get a new one, log in again, or keep the old token in **Authorize**, call `POST /api/auth/refresh` with the `refreshToken` from the last response, and paste the new `accessToken` into **Authorize**.

A password reset code (`POST /api/auth/forgot-password`) is sent by the Worker and arrives in the smtp4dev inbox at http://localhost:3000. The test accounts use `@example.com` addresses, for example `mobile@example.com`.

## Development

Adding a migration (from the repository root; no running database is needed):

```
dotnet tool restore
dotnet ef migrations add <Name> -p backend/eTeren.Database -s backend/eTeren.API
```

The API applies new migrations on its next start. To start again from an empty database run `docker compose down -v` (this also removes uploaded images and the RabbitMQ and smtp4dev data).

Training the species model (optional: the trained model is committed in `models/`, so the reviewer needs no training step). Put the photos in one folder per species, named by its scientific name, then run from the repository root:

```
dotnet run --project backend/eTeren.ML.Trainer -- data/proof models/species-model.zip
```

The trainer splits the photos 70/15/15 with a fixed seed, retrains the last layer of MobileNet V2 and prints the test accuracy. Rebuild the worker image afterwards (`docker compose up --build`).

## Data sources

The current model in `models/` is a small proof model for two grasshopper species (*Oedipoda caerulescens*, *Calliptamus italicus*), trained on 50 research-grade iNaturalist photos licensed CC BY, CC BY-NC or CC0. The photos are not committed. It will be replaced by the final model, with a full attribution list.

### Photos of the species catalogue

The photos in `backend/eTeren.Database/Seed/Images` are research-grade observations from [iNaturalist](https://www.inaturalist.org). They were resized to at most 800 pixels and are used for a non-commercial student project under the licences below: [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) and [CC BY-NC 4.0](https://creativecommons.org/licenses/by-nc/4.0/).

| File | Author | Licence | Observation |
| --- | --- | --- | --- |
| `calliptamus-italicus-1.jpg` | Manuel Raab | CC BY-NC 4.0 | [386519117](https://www.inaturalist.org/observations/386519117) |
| `calliptamus-italicus-2.jpg` | Jakob Fahr | CC BY-NC 4.0 | [128272463](https://www.inaturalist.org/observations/128272463) |
| `oedipoda-caerulescens-1.jpg` | Kostas Zontanos | CC BY 4.0 | [8025035](https://www.inaturalist.org/observations/8025035) |
| `oedipoda-caerulescens-2.jpg` | Jakob Fahr | CC BY-NC 4.0 | [130161486](https://www.inaturalist.org/observations/130161486) |
| `chorthippus-brunneus-1.jpg` | Denis Doucet | CC BY-NC 4.0 | [100316124](https://www.inaturalist.org/observations/100316124) |
| `pezotettix-giornae-1.jpg` | lastovka | CC BY-NC 4.0 | [231677181](https://www.inaturalist.org/observations/231677181) |
| `anacridium-aegyptium-1.jpg` | Afonso D.G.V | CC BY-NC 4.0 | [60945351](https://www.inaturalist.org/observations/60945351) |
| `saga-pedo-1.jpg` | not stated | CC0 1.0 | [99215683](https://www.inaturalist.org/observations/99215683) |
| `saga-pedo-2.jpg` | potoftea | CC BY-NC 4.0 | [95938497](https://www.inaturalist.org/observations/95938497) |
| `tettigonia-viridissima-1.jpg` | Adrian Richter | CC BY-NC 4.0 | [14639840](https://www.inaturalist.org/observations/14639840) |
| `decticus-verrucivorus-1.jpg` | Leo and Davide Berton | CC BY-NC 4.0 | [31869330](https://www.inaturalist.org/observations/31869330) |
| `decticus-verrucivorus-2.jpg` | Corinna Herr | CC BY-NC 4.0 | [48163440](https://www.inaturalist.org/observations/48163440) |
| `gryllus-campestris-1.jpg` | Roman | CC BY 4.0 | [148327792](https://www.inaturalist.org/observations/148327792) |
| `oecanthus-pellucens-1.jpg` | Kostas Zontanos | CC BY 4.0 | [16596796](https://www.inaturalist.org/observations/16596796) |
| `papilio-machaon-1.jpg` | daniel_j_field | CC BY-NC 4.0 | [87537450](https://www.inaturalist.org/observations/87537450) |
| `papilio-machaon-2.jpg` | Pablo Camba | CC BY-NC 4.0 | [142314050](https://www.inaturalist.org/observations/142314050) |
| `iphiclides-podalirius-1.jpg` | Alberto Colatore | CC BY-NC 4.0 | [93426603](https://www.inaturalist.org/observations/93426603) |
| `parnassius-apollo-1.jpg` | Ринат Султанов | CC BY-NC 4.0 | [50189197](https://www.inaturalist.org/observations/50189197) |
| `parnassius-apollo-2.jpg` | winu | CC BY-NC 4.0 | [73915546](https://www.inaturalist.org/observations/73915546) |
| `aglais-io-1.jpg` | Dimitǎr Boevski | CC BY 4.0 | [203242996](https://www.inaturalist.org/observations/203242996) |
| `gonepteryx-rhamni-1.jpg` | SteveM4560 | CC BY 4.0 | [155717132](https://www.inaturalist.org/observations/155717132) |
| `lucanus-cervus-1.jpg` | Elias | CC BY 4.0 | [289571703](https://www.inaturalist.org/observations/289571703) |
| `coccinella-septempunctata-1.jpg` | Thomas Shahan | CC BY-NC 4.0 | [221740300](https://www.inaturalist.org/observations/221740300) |
| `aquila-chrysaetos-1.jpg` | kjohnston406 | CC BY-NC 4.0 | [8993381](https://www.inaturalist.org/observations/8993381) |
| `buteo-buteo-1.jpg` | Kurilin M S | CC BY-NC 4.0 | [148611081](https://www.inaturalist.org/observations/148611081) |
| `dendrocopos-major-1.jpg` | Paul Cools | CC BY-NC 4.0 | [2780919](https://www.inaturalist.org/observations/2780919) |
| `dendrocopos-major-2.jpg` | Ольга Курякова | CC BY-NC 4.0 | [69839273](https://www.inaturalist.org/observations/69839273) |
| `garrulus-glandarius-1.jpg` | Luigi Andena | CC BY-NC 4.0 | [152763433](https://www.inaturalist.org/observations/152763433) |
| `podarcis-muralis-1.jpg` | robchighine | CC BY-NC 4.0 | [378337421](https://www.inaturalist.org/observations/378337421) |
| `vipera-ammodytes-1.jpg` | Alex Ville | CC BY-NC 4.0 | [40805574](https://www.inaturalist.org/observations/40805574) |
| `vipera-ammodytes-2.jpg` | Manuel Raab | CC BY-NC 4.0 | [217588336](https://www.inaturalist.org/observations/217588336) |
| `testudo-hermanni-1.jpg` | wp-polzin | CC BY-NC 4.0 | [252055251](https://www.inaturalist.org/observations/252055251) |
| `salamandra-salamandra-1.jpg` | carnifex | CC BY 4.0 | [110282789](https://www.inaturalist.org/observations/110282789) |
| `salamandra-salamandra-2.jpg` | Thorsten Usée | CC BY-NC 4.0 | [28756442](https://www.inaturalist.org/observations/28756442) |
| `bufo-bufo-1.jpg` | Jaroslav Gottfried | CC BY-NC 4.0 | [226280173](https://www.inaturalist.org/observations/226280173) |
| `ursus-arctos-1.jpg` | Annika Lindqvist | CC BY 4.0 | [7383584](https://www.inaturalist.org/observations/7383584) |
| `vulpes-vulpes-1.jpg` | Joanne Muis Redwood | CC BY-NC 4.0 | [5305215](https://www.inaturalist.org/observations/5305215) |
| `capreolus-capreolus-1.jpg` | Manuel Raab | CC BY-NC 4.0 | [239990670](https://www.inaturalist.org/observations/239990670) |
| `orchis-militaris-1.jpg` | Piotr Lukasik | CC BY 4.0 | [286072421](https://www.inaturalist.org/observations/286072421) |
| `salvia-pratensis-1.jpg` | Patrick Hacker | CC BY 4.0 | [271236978](https://www.inaturalist.org/observations/271236978) |
| `helleborus-odorus-1.jpg` | sanca13 | CC BY-NC 4.0 | [74434700](https://www.inaturalist.org/observations/74434700) |
| `picea-omorika-1.jpg` | Thomas Gyselinck | CC BY 4.0 | [66692889](https://www.inaturalist.org/observations/66692889) |
| `fagus-sylvatica-1.jpg` | Jakob Fahr | CC BY-NC 4.0 | [1890535](https://www.inaturalist.org/observations/1890535) |
| `asplenium-trichomanes-1.jpg` | agtnatura | CC BY-NC 4.0 | [399600392](https://www.inaturalist.org/observations/399600392) |

The font Inter in the desktop application is licensed under the SIL Open Font License (`ui/eteren_desktop/assets/fonts/OFL.txt`). Maps use OpenStreetMap tiles, © OpenStreetMap contributors.
