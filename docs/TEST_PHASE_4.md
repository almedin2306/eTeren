# Phase 4: manual test

Goal from the specification: "Every reference table has working CRUD with search, paging and blocked deletes; validation rules hold."

Start the API with `docker compose up --build`, then the desktop application:

```
cd ui/eteren_desktop
flutter run -d windows --dart-define=API_BASE_URL=http://localhost:5000
```

## 1. Login

| # | Do | Expect |
| --- | --- | --- |
| 1.1 | Click **Log in** with empty fields | A message under each field |
| 1.2 | `desktop` with a wrong password | "Incorrect username or password." |
| 1.3 | `mobile` / `test` | Refused, with a pointer to the mobile application |
| 1.4 | `researcher` / `test` | Only **Species catalog** in the sidebar |
| 1.5 | Log out, then `desktop` / `test` | **Species catalog** and **Reference data** |
| 1.6 | Log out, **Forgot your password?**, enter `abc` | Message about the e-mail format |
| 1.7 | Enter `researcher@example.com`, then a wrong code and a new password | Message under the code. Do not enter the real code from http://localhost:3000, unless you want to change the password |

## 2. Reference data

Log in as `desktop`. Do steps 2.1 to 2.8 for every table: Countries, Cities, Categories, Subcategories, Families, Genera, Habitats, Sexes, Life stages, Observation methods, Occupations, Trip difficulties.

| # | Do | Expect |
| --- | --- | --- |
| 2.1 | **Add**, then **Save** on the empty form | Messages under the required fields |
| 2.2 | Enter the name of an existing row (for tables with a parent: with the same parent) | "... already has this name. Enter a different one." |
| 2.3 | Enter `Test row` and save | A message with the name; the row is first in the list |
| 2.4 | Search for `test row` | Only the new row |
| 2.5 | Open it, change the name to `Test row 2`, save | The new name is in the list without a refresh |
| 2.6 | Open it, **Delete**, **Cancel** in the question | The row is still there |
| 2.7 | **Delete** and confirm | The row is gone |
| 2.8 | In tables with a parent: choose a value in the filter | Only rows of that parent |

Paging (Cities has 30 rows):

| # | Do | Expect |
| --- | --- | --- |
| 2.9 | Click **>** twice | `11–20 of 30`, then `21–30 of 30`; **>** is disabled |
| 2.10 | Choose 50 rows per page | All 30 rows on one page |

Blocked deletes. Open the row; **Delete** is disabled and the reason is next to it:

| # | Table and row | Reason |
| --- | --- | --- |
| 2.11 | Countries, Croatia | Used by 2 cities |
| 2.12 | Cities, Mostar | Used by 2 users |
| 2.13 | Categories, Plants | Used by 3 subcategories |
| 2.14 | Subcategories, Orthoptera | Used by 3 families |
| 2.15 | Families, Acrididae | Used by 6 genera |
| 2.16 | Genera, Saga | Used by 1 species |
| 2.17 | Occupations, Entomologist | Used by 1 user |

Habitats, sexes, life stages, observation methods and trip difficulties are used only by observations and trips, which do not exist before phases 7 and 9. Their blocked deletes are tested then.

City location:

| # | Do | Expect |
| --- | --- | --- |
| 2.18 | Add a city without a location | "Pick the location of the city on the map." |
| 2.19 | **Pick on map**, click the map, **Use this location** | The pin and the coordinates are in the form. Delete the city afterwards |

## 3. Species catalogue

| # | Do | Expect |
| --- | --- | --- |
| 3.1 | Open the catalogue | 35 species with images |
| 3.2 | Search for `locust` | Egyptian locust and Italian locust |
| 3.3 | Category **Animals**, subcategory **Orthoptera** | 10 species; the family filter offers 3 families |
| 3.4 | Click the header **Species**, then again | Alphabetical order, then the newest first |
| 3.5 | **Add species**, **Save** | Messages under the name and the taxonomy |
| 3.6 | Enter `Isophya modesta`, family Tettigoniidae | Category and subcategory are filled in |
| 3.7 | **+** next to the genus, add `Isophya` | The genus is chosen; the typed name is still there |
| 3.8 | Upload two images, click the star on the second | The second one is **Primary** |
| 3.9 | Rename a text file to `test.jpg` and upload it | It is not added; the message names the allowed formats |
| 3.10 | **Save** | The species is first in the list, with the chosen image |
| 3.11 | Open it, change the common name, click **Reference data** in the sidebar | "Discard changes?"; **Cancel** keeps the form |
| 3.12 | Open a species, change it, click **Save** and at once another row | "Please wait until the current action is finished."; nothing is lost (hard to hit on a fast computer) |
| 3.13 | Delete the species, then the genus `Isophya` in the reference data | Both are deleted |

## 4. Rights, in Swagger

Open http://localhost:5000/swagger and log in as described in the README.

| # | Do | Expect |
| --- | --- | --- |
| 4.1 | `GET /api/habitats` without a token | 401 |
| 4.2 | `POST /api/habitats` as `researcher` | 403 |
| 4.3 | `POST /api/species` as `mobile` | 403 |
| 4.4 | `GET /api/habitats` with `PageSize` 101 as `desktop` | 400, "Enter a page size from 1 to 100." |
