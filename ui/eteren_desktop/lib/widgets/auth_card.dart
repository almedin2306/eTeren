import 'package:material_ui/material_ui.dart';

import '../core/app_theme.dart';

/// The centred card of the screens that are shown before login.
class AuthCard extends StatelessWidget {
  const AuthCard({required this.child, super.key});

  final Widget child;

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Center(
        child: SingleChildScrollView(
          padding: const EdgeInsets.all(AppSpacing.l),
          child: SizedBox(
            width: AppSizes.loginCardWidth,
            child: Card(
              child: Padding(padding: const EdgeInsets.all(AppSpacing.xl), child: child),
            ),
          ),
        ),
      ),
    );
  }
}
