import 'package:material_ui/material_ui.dart';

import '../core/app_theme.dart';
import 'message_banner.dart';

/// Data that the screen needs could not be loaded.
class RetryBanner extends StatelessWidget {
  const RetryBanner({required this.message, required this.onRetry, super.key});

  final String message;
  final VoidCallback onRetry;

  @override
  Widget build(BuildContext context) => Row(
    spacing: AppSpacing.m,
    children: [
      Expanded(child: MessageBanner.error(message)),
      OutlinedButton(onPressed: onRetry, child: const Text('Try again')),
    ],
  );
}
