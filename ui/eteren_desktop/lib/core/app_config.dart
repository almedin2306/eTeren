/// Configuration given at build time: `--dart-define=API_BASE_URL=http://localhost:5000`.
abstract final class AppConfig {
  static const apiBaseUrl = String.fromEnvironment('API_BASE_URL', defaultValue: 'http://localhost:5000');

  static const mapTilesUrl = String.fromEnvironment(
    'MAP_TILES_URL',
    defaultValue: 'https://tile.openstreetmap.org/{z}/{x}/{y}.png',
  );

  /// How the application introduces itself to the map server.
  static const mapClientName = String.fromEnvironment('MAP_CLIENT_NAME', defaultValue: 'ba.eteren.desktop');
}
