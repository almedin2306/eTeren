import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';

import '../core/app_theme.dart';

/// A message that belongs to the whole form and not to one field.
class MessageBanner extends StatelessWidget {
  const MessageBanner.error(this.message, {super.key})
    : _icon = LucideIcons.circleAlert,
      _color = AppColors.error,
      _background = AppColors.errorContainer;

  const MessageBanner.success(this.message, {super.key})
    : _icon = LucideIcons.circleCheck,
      _color = AppColors.success,
      _background = AppColors.successContainer;

  final String message;
  final IconData _icon;
  final Color _color;
  final Color _background;

  @override
  Widget build(BuildContext context) {
    return Container(
      padding: const EdgeInsets.all(AppSpacing.m),
      decoration: BoxDecoration(color: _background, borderRadius: BorderRadius.circular(AppSizes.controlRadius)),
      child: Row(
        children: [
          Icon(_icon, color: _color),
          const SizedBox(width: AppSpacing.s),
          Expanded(
            child: Text(message, style: Theme.of(context).textTheme.bodyMedium?.copyWith(color: _color)),
          ),
        ],
      ),
    );
  }
}
