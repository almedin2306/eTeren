import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';

import '../core/app_theme.dart';
import '../models/reference_item.dart';

/// A filter above a list: shows its name, or the chosen value on a green background.
class FilterMenu extends StatelessWidget {
  const FilterMenu({
    required this.label,
    required this.allLabel,
    required this.options,
    required this.value,
    required this.onChanged,
    super.key,
  });

  final String label;
  final String allLabel;
  final List<ReferenceItem> options;
  final int? value;
  final ValueChanged<int?> onChanged;

  @override
  Widget build(BuildContext context) {
    final selected = options.where((option) => option.id == value).firstOrNull;

    return MenuAnchor(
      style: const MenuStyle(maximumSize: WidgetStatePropertyAll(Size.fromHeight(AppSizes.menuMaxHeight))),
      menuChildren: [
        MenuItemButton(onPressed: () => onChanged(null), child: Text(allLabel)),
        for (final option in options)
          MenuItemButton(
            onPressed: () => onChanged(option.id),
            trailingIcon: option.id == value ? const Icon(LucideIcons.check) : null,
            child: Text(option.name),
          ),
      ],
      builder: (context, menu, _) => OutlinedButton(
        style: OutlinedButton.styleFrom(
          padding: const EdgeInsets.symmetric(horizontal: AppSpacing.m),
          backgroundColor: selected == null ? null : AppColors.selection,
          foregroundColor: AppColors.text,
          shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(AppSizes.controlRadius)),
          side: BorderSide(color: selected == null ? AppColors.secondaryText : AppColors.selection),
        ),
        onPressed: () => menu.isOpen ? menu.close() : menu.open(),
        child: Row(
          mainAxisSize: MainAxisSize.min,
          spacing: AppSpacing.s,
          children: [
            if (selected != null) const Icon(LucideIcons.check, size: AppSizes.icon),
            Text(selected?.name ?? label),
            const Icon(LucideIcons.chevronDown, size: AppSizes.icon),
          ],
        ),
      ),
    );
  }
}
