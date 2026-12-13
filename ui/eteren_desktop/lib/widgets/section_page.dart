import 'package:material_ui/material_ui.dart';

import '../core/app_section.dart';
import '../core/app_theme.dart';

/// The frame of every screen in the content area: where the user is, the title, the main actions and the content.
class SectionPage extends StatelessWidget {
  const SectionPage({required this.section, required this.child, this.actions = const [], super.key});

  final AppSection section;
  final List<Widget> actions;
  final Widget child;

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;

    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        Container(
          height: AppSizes.headerHeight,
          padding: const EdgeInsets.symmetric(horizontal: AppSpacing.l),
          child: Row(
            children: [
              Expanded(
                child: Column(
                  mainAxisAlignment: MainAxisAlignment.center,
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      '${section.group} / ${section.title}',
                      style: textTheme.bodySmall?.copyWith(color: AppColors.secondaryText),
                    ),
                    Text(section.title, style: textTheme.headlineSmall),
                  ],
                ),
              ),
              ...actions,
            ],
          ),
        ),
        const Divider(),
        Expanded(
          child: Padding(padding: const EdgeInsets.all(AppSpacing.l), child: child),
        ),
      ],
    );
  }
}
