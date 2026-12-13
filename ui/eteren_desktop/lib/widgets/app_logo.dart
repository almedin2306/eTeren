import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';

import '../core/app_theme.dart';

class AppLogo extends StatelessWidget {
  const AppLogo({super.key});

  @override
  Widget build(BuildContext context) {
    return Row(
      mainAxisSize: MainAxisSize.min,
      children: [
        Container(
          padding: const EdgeInsets.all(AppSpacing.s),
          decoration: BoxDecoration(
            color: AppColors.primary,
            borderRadius: BorderRadius.circular(AppSizes.controlRadius),
          ),
          child: const Icon(LucideIcons.leaf, color: AppColors.card),
        ),
        const SizedBox(width: AppSpacing.s),
        Text('eTeren', style: Theme.of(context).textTheme.titleLarge),
      ],
    );
  }
}
