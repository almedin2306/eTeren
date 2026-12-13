import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../core/app_section.dart';
import '../models/user.dart';
import '../providers/auth_provider.dart';
import '../providers/unsaved_changes.dart';
import '../widgets/app_sidebar.dart';
import 'reference_data_screen.dart';
import 'species_catalog_screen.dart';

/// The frame around every screen of a logged-in user: the sidebar and the chosen section.
class HomeScreen extends StatefulWidget {
  const HomeScreen({required this.user, super.key});

  final User user;

  @override
  State<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends State<HomeScreen> {
  final _unsavedChanges = UnsavedChanges();
  late final _sections = AppSection.visibleTo(widget.user);
  late AppSection _selected = _sections.first;

  Future<void> _select(AppSection section) async {
    if (section != _selected && await _unsavedChanges.confirmLeaving(context) && mounted) {
      setState(() => _selected = section);
    }
  }

  Future<void> _logout() async {
    if (await _unsavedChanges.confirmLeaving(context) && mounted) {
      await context.read<AuthProvider>().logout();
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Row(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          AppSidebar(
            user: widget.user,
            sections: _sections,
            selected: _selected,
            onSelected: _select,
            onLogout: _logout,
          ),
          Expanded(
            child: Provider.value(
              value: _unsavedChanges,
              child: switch (_selected) {
                AppSection.speciesCatalog => const SpeciesCatalogScreen(),
                AppSection.referenceData => const ReferenceDataScreen(),
              },
            ),
          ),
        ],
      ),
    );
  }
}
