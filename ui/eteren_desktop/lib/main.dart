import 'package:http/http.dart' as http;
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import 'core/api_client.dart';
import 'core/app_config.dart';
import 'core/app_theme.dart';
import 'providers/auth_provider.dart';
import 'screens/home_screen.dart';
import 'screens/login_screen.dart';
import 'services/image_cache.dart';
import 'services/reference_service.dart';
import 'services/species_service.dart';

void main() {
  final api = ApiClient(http.Client(), baseUrl: AppConfig.apiBaseUrl);
  runApp(createApp(api));
}

/// The application with everything its screens read through `provider`.
Widget createApp(ApiClient api) => MultiProvider(
  providers: [
    ChangeNotifierProvider(create: (_) => AuthProvider(api)),
    Provider(create: (_) => ReferenceService(api)),
    Provider(create: (context) => SpeciesService(api, context.read<ReferenceService>())),
    Provider(create: (_) => ApiImageCache(api)),
  ],
  child: const ETerenApp(),
);

class ETerenApp extends StatelessWidget {
  const ETerenApp({super.key});

  @override
  Widget build(BuildContext context) {
    // Login, logout and an expired session change the user, and the right screen follows from it.
    final user = context.watch<AuthProvider>().user;

    return MaterialApp(
      // A new key starts a new navigator, so no dialog or page of the previous session stays open after a logout.
      key: ValueKey(user),
      title: 'eTeren',
      debugShowCheckedModeBanner: false,
      theme: AppTheme.light,
      home: user == null ? const LoginScreen() : HomeScreen(user: user),
    );
  }
}
