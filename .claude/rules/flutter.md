---
paths:
  - "ui/**"
---

# Flutter rules (from the RS II course rules)

- Match the mockup in `docs/mockups/` for the screen you build. Open it with the Read tool first.
- Colours, text styles and spacing only from the app's theme file. Font Inter, Material 3.
- One API client: base URL from `String.fromEnvironment('API_BASE_URL')`, token handling, 401 -> refresh or go to login, backend validation messages shown to the user.
- Forms: required fields marked with *, errors under the field stating the expected format, specific success message. Edit forms never require a new password.
- Controls: switch or checkbox for booleans, date/time pickers for dates, dropdowns filled from the API, map picker for coordinates. Never show database ids.
- Dialogs have an X in the top right corner. Pushed screens have a Back button. Irreversible actions need a confirmation dialog. Disabled actions explain why.
- Lists show the image next to the name when the entity has one. After saving, the new record appears at the top without a manual refresh.
- Notifications refresh live through SignalR, never with a refresh button.
- Independent requests run together with `Future.wait`. Images load by URL with caching, never base64 decoding in `build`.
- Remove any widget that has no working function. Run `flutter analyze` and fix every issue before finishing.
