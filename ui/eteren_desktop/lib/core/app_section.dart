import 'package:flutter/widgets.dart';
import 'package:lucide_icons_flutter/lucide_icons.dart';

import '../models/user.dart';

/// The screens in the sidebar, in the order in which they are shown.
enum AppSection {
  speciesCatalog('Species catalog', 'Field data', LucideIcons.bookOpen),
  referenceData('Reference data', 'Administration', LucideIcons.database, adminOnly: true);

  const AppSection(this.title, this.group, this.icon, {this.adminOnly = false});

  final String title;
  final String group;
  final IconData icon;
  final bool adminOnly;

  static List<AppSection> visibleTo(User user) =>
      values.where((section) => user.isAdmin || !section.adminOnly).toList();
}
