import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';

import '../core/app_section.dart';
import '../core/app_theme.dart';
import '../models/user.dart';
import 'app_logo.dart';

class AppSidebar extends StatelessWidget {
  const AppSidebar({
    required this.user,
    required this.sections,
    required this.selected,
    required this.onSelected,
    required this.onLogout,
    super.key,
  });

  final User user;
  final List<AppSection> sections;
  final AppSection selected;
  final ValueChanged<AppSection> onSelected;
  final VoidCallback onLogout;

  @override
  Widget build(BuildContext context) {
    return Container(
      width: AppSizes.sidebarWidth,
      padding: const EdgeInsets.all(AppSpacing.m),
      decoration: const BoxDecoration(
        color: AppColors.sidebar,
        border: Border(right: BorderSide(color: AppColors.border)),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Row(
            children: [
              const AppLogo(),
              const SizedBox(width: AppSpacing.s),
              _RoleBadge(user.isAdmin ? 'Admin' : 'Researcher'),
            ],
          ),
          const SizedBox(height: AppSpacing.m),
          // The items paint their selection on the nearest Material, which must lie above the colour of the sidebar.
          Expanded(
            child: Material(
              type: MaterialType.transparency,
              child: ListView(children: _buildItems(context)),
            ),
          ),
          const Divider(),
          const SizedBox(height: AppSpacing.m),
          _CurrentUser(user: user, onLogout: onLogout),
        ],
      ),
    );
  }

  List<Widget> _buildItems(BuildContext context) => [
    for (final (index, section) in sections.indexed) ...[
      if (index == 0 || section.group != sections[index - 1].group)
        Padding(
          padding: const EdgeInsets.fromLTRB(AppSpacing.m, AppSpacing.m, AppSpacing.m, AppSpacing.s),
          child: Text(
            section.group,
            style: Theme.of(context).textTheme.bodySmall?.copyWith(color: AppColors.secondaryText),
          ),
        ),
      _SectionItem(section: section, selected: section == selected, onTap: () => onSelected(section)),
    ],
  ];
}

class _SectionItem extends StatelessWidget {
  const _SectionItem({required this.section, required this.selected, required this.onTap});

  final AppSection section;
  final bool selected;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;

    return ListTile(
      selected: selected,
      onTap: onTap,
      leading: Icon(section.icon),
      title: Text(section.title, style: selected ? textTheme.labelLarge : textTheme.bodyMedium),
    );
  }
}

class _RoleBadge extends StatelessWidget {
  const _RoleBadge(this.label);

  final String label;

  @override
  Widget build(BuildContext context) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: AppSpacing.s, vertical: AppSpacing.xs),
      decoration: BoxDecoration(color: AppColors.selection, borderRadius: BorderRadius.circular(AppSizes.cardRadius)),
      child: Text(label, style: Theme.of(context).textTheme.labelLarge?.copyWith(color: AppColors.darkGreen)),
    );
  }
}

class _CurrentUser extends StatelessWidget {
  const _CurrentUser({required this.user, required this.onLogout});

  final User user;
  final VoidCallback onLogout;

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;

    return Row(
      children: [
        CircleAvatar(
          backgroundColor: AppColors.darkGreen,
          child: Text(user.initials, style: textTheme.labelLarge?.copyWith(color: AppColors.card)),
        ),
        const SizedBox(width: AppSpacing.s),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(user.fullName, style: textTheme.labelLarge, overflow: TextOverflow.ellipsis),
              Text(user.isAdmin ? 'Administrator' : 'Researcher', style: textTheme.bodySmall),
            ],
          ),
        ),
        IconButton(tooltip: 'Log out', icon: const Icon(LucideIcons.logOut), onPressed: onLogout),
      ],
    );
  }
}
