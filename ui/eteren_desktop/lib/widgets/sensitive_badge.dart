import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';

import '../core/app_theme.dart';

class SensitiveBadge extends StatelessWidget {
  const SensitiveBadge({super.key});

  @override
  Widget build(BuildContext context) {
    return Align(
      alignment: Alignment.centerLeft,
      child: Container(
        padding: const EdgeInsets.symmetric(horizontal: AppSpacing.s, vertical: AppSpacing.xs),
        decoration: BoxDecoration(
          color: AppColors.warningContainer,
          borderRadius: BorderRadius.circular(AppSizes.cardRadius),
        ),
        child: Row(
          mainAxisSize: MainAxisSize.min,
          spacing: AppSpacing.xs,
          children: [
            const Icon(LucideIcons.lock, size: AppSizes.smallIcon, color: AppColors.warning),
            Text('Sensitive', style: Theme.of(context).textTheme.labelLarge?.copyWith(color: AppColors.warning)),
          ],
        ),
      ),
    );
  }
}
