import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';

import '../core/app_theme.dart';

/// The Delete button of an edit form. When the record is in use the button is disabled and the reason stands next to it.
class DeleteAction extends StatelessWidget {
  const DeleteAction({required this.blockedReason, required this.onPressed, super.key});

  final String? blockedReason;
  final VoidCallback? onPressed;

  @override
  Widget build(BuildContext context) {
    return Row(
      children: [
        FilledButton.icon(
          style: FilledButton.styleFrom(
            backgroundColor: AppColors.errorContainer,
            foregroundColor: AppColors.error,
            iconColor: blockedReason == null ? AppColors.error : null,
          ),
          onPressed: blockedReason == null ? onPressed : null,
          icon: const Icon(LucideIcons.trash2),
          label: const Text('Delete'),
        ),
        const SizedBox(width: AppSpacing.m),
        Expanded(child: Text(blockedReason ?? '', style: Theme.of(context).textTheme.bodySmall)),
      ],
    );
  }
}
