import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../core/api_exception.dart';
import '../core/app_section.dart';
import '../core/app_theme.dart';
import '../models/reference_item.dart';
import '../models/species.dart';
import '../models/taxonomy.dart';
import '../providers/paged_list_controller.dart';
import '../providers/unsaved_changes.dart';
import '../services/species_service.dart';
import '../widgets/api_image.dart';
import '../widgets/app_dialog.dart';
import '../widgets/filter_menu.dart';
import '../widgets/paged_list_card.dart';
import '../widgets/retry_banner.dart';
import '../widgets/search_field.dart';
import '../widgets/section_page.dart';
import '../widgets/sensitive_badge.dart';
import '../widgets/species_panel.dart';

class SpeciesCatalogScreen extends StatefulWidget {
  const SpeciesCatalogScreen({super.key});

  @override
  State<SpeciesCatalogScreen> createState() => _SpeciesCatalogScreenState();
}

class _SpeciesCatalogScreenState extends State<SpeciesCatalogScreen> {
  /// Below this width, when the panel is open, the list keeps only its most important columns.
  static const _wideListWidth = 680.0;

  late final SpeciesService _service = context.read<SpeciesService>();
  late final UnsavedChanges _unsavedChanges = context.read<UnsavedChanges>();
  late final _list = PagedListController<SpeciesRow>(
    ({required page, required pageSize, search}) => _service.getPage(
      page: page,
      pageSize: pageSize,
      search: search,
      sort: _sort,
      categoryId: _categoryId,
      subcategoryId: _subcategoryId,
      familyId: _familyId,
    ),
  );
  final _search = TextEditingController();

  SpeciesSort _sort = SpeciesSort.newest;
  int? _categoryId;
  int? _subcategoryId;
  int? _familyId;

  /// Null while it is loading.
  Taxonomy? _taxonomy;
  String? _taxonomyError;

  bool _panelOpen = false;
  int? _openSpeciesId;

  /// Grows with every opening, so the panel never keeps what was typed for another species.
  int _panelVersion = 0;

  @override
  void initState() {
    super.initState();
    _loadTaxonomy();
  }

  @override
  void dispose() {
    _list.dispose();
    _search.dispose();
    super.dispose();
  }

  Future<void> _loadTaxonomy() async {
    setState(() => _taxonomyError = null);
    try {
      await _reloadTaxonomy();
    } on ApiException catch (exception) {
      if (mounted) {
        setState(() => _taxonomyError = exception.message);
      }
    }
  }

  Future<Taxonomy> _reloadTaxonomy() async {
    final taxonomy = await _service.getTaxonomy();
    if (mounted) {
      setState(() => _taxonomy = taxonomy);
    }
    return taxonomy;
  }

  /// Adds a genus that was just saved, so it can be chosen without another request. Only when its family is also new
  /// the whole taxonomy is read again.
  Future<Taxonomy> _addGenus(ReferenceItem genus) async {
    final taxonomy = _taxonomy!;
    if (!taxonomy.hasFamily(genus.parentId!)) {
      return _reloadTaxonomy();
    }

    final extended = taxonomy.withGenus(genus);
    setState(() => _taxonomy = extended);
    return extended;
  }

  void _changeFilters({int? categoryId, int? subcategoryId, int? familyId}) {
    setState(() {
      _categoryId = categoryId;
      _subcategoryId = subcategoryId;
      _familyId = familyId;
    });
    _list.showFirstPage();
  }

  /// A second click on the same column returns to the newest first.
  void _toggleSort(SpeciesSort sort) {
    setState(() => _sort = _sort == sort ? SpeciesSort.newest : sort);
    _list.showFirstPage();
  }

  Future<void> _openPanel(int? speciesId) async {
    if (await _unsavedChanges.confirmLeaving(context) && mounted) {
      setState(() {
        _panelOpen = true;
        _openSpeciesId = speciesId;
        _panelVersion++;
      });
    }
  }

  Future<void> _closePanel() async {
    if (await _unsavedChanges.confirmLeaving(context) && mounted) {
      _hidePanel();
    }
  }

  void _hidePanel() => setState(() {
    _panelOpen = false;
    _openSpeciesId = null;
    _unsavedChanges.exist = false;
  });

  void _onDone(String message) {
    final wasNew = _openSpeciesId == null;
    showMessage(context, message);
    _hidePanel();
    if (wasNew) {
      _showNewest();
    } else {
      _list.reload();
    }
  }

  /// Without search, filters and sorting the species that was just added is the first one.
  void _showNewest() {
    _search.clear();
    setState(() {
      _sort = SpeciesSort.newest;
      _categoryId = _subcategoryId = _familyId = null;
    });
    _list.clearSearch();
  }

  /// Why a species cannot be added, or null when it can.
  String? get _addBlockedReason => switch (_taxonomy) {
    null => _taxonomyError ?? 'Loading categories...',
    Taxonomy(families: []) => 'Add a family in the reference data first: every species belongs to one.',
    _ => null,
  };

  @override
  Widget build(BuildContext context) {
    final blockedReason = _addBlockedReason;
    final taxonomy = _taxonomy;

    return SectionPage(
      section: AppSection.speciesCatalog,
      actions: [
        Tooltip(
          message: blockedReason ?? '',
          child: FilledButton.icon(
            onPressed: blockedReason == null ? () => _openPanel(null) : null,
            icon: const Icon(LucideIcons.plus),
            label: const Text('Add species'),
          ),
        ),
      ],
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        spacing: AppSpacing.l,
        children: [
          Expanded(
            child: LayoutBuilder(
              builder: (context, constraints) => _buildList(wide: constraints.maxWidth >= _wideListWidth),
            ),
          ),
          if (_panelOpen && taxonomy != null)
            SizedBox(
              width: AppSizes.sidePanelWidth,
              child: SpeciesPanel(
                key: ValueKey(_panelVersion),
                speciesId: _openSpeciesId,
                taxonomy: taxonomy,
                reloadTaxonomy: _reloadTaxonomy,
                addGenus: _addGenus,
                onStored: _list.reload,
                onDone: _onDone,
                onClose: _closePanel,
              ),
            ),
        ],
      ),
    );
  }

  Widget _buildList({required bool wide}) {
    return PagedListCard<SpeciesRow>(
      controller: _list,
      emptyText: 'No species found.',
      onOpen: (species) {
        if (_taxonomy != null) {
          _openPanel(species.id);
        }
      },
      isSelected: (species) => _panelOpen && species.id == _openSpeciesId,
      toolbar: _buildToolbar(wide: wide),
      columns: [
        ListColumn(
          title: 'Species',
          flex: wide ? 5 : 6,
          sorted: _sort == SpeciesSort.scientificName,
          onSort: () => _toggleSort(SpeciesSort.scientificName),
          cell: _SpeciesCell.new,
        ),
        if (wide) ListColumn(title: 'Family', flex: 2, cell: (species) => Text(species.familyName)),
        ListColumn(
          title: 'Observations',
          shortTitle: wide ? null : 'Obs.',
          flex: 2,
          sorted: _sort == SpeciesSort.mostObserved,
          onSort: () => _toggleSort(SpeciesSort.mostObserved),
          cell: (species) => Text('${species.observationCount}', style: Theme.of(context).textTheme.labelLarge),
        ),
        ListColumn(
          title: 'Flags',
          flex: wide ? 2 : 3,
          cell: (species) => species.isSensitive ? const SensitiveBadge() : const SizedBox.shrink(),
        ),
      ],
    );
  }

  Widget _buildToolbar({required bool wide}) {
    final search = SearchField(controller: _search, hint: 'Scientific or common name', onChanged: _list.search);
    final filters = _buildFilters();

    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      spacing: AppSpacing.m,
      children: [
        if (wide)
          Row(
            spacing: AppSpacing.m,
            children: [
              Expanded(child: search),
              ...filters,
            ],
          )
        else ...[
          search,
          Wrap(spacing: AppSpacing.s, runSpacing: AppSpacing.s, children: filters),
        ],
        if (_taxonomyError case final error?) RetryBanner(message: error, onRetry: _loadTaxonomy),
      ],
    );
  }

  List<Widget> _buildFilters() {
    final taxonomy = _taxonomy ?? const Taxonomy.empty();

    return [
      FilterMenu(
        label: 'Category',
        allLabel: 'All categories',
        options: taxonomy.categories,
        value: _categoryId,
        onChanged: (id) => _changeFilters(categoryId: id),
      ),
      FilterMenu(
        label: 'Subcategory',
        allLabel: 'All subcategories',
        options: taxonomy.subcategoriesOf(_categoryId),
        value: _subcategoryId,
        onChanged: (id) => _changeFilters(categoryId: _categoryId, subcategoryId: id),
      ),
      FilterMenu(
        label: 'Family',
        allLabel: 'All families',
        options: taxonomy.familiesOf(categoryId: _categoryId, subcategoryId: _subcategoryId),
        value: _familyId,
        onChanged: (id) => _changeFilters(categoryId: _categoryId, subcategoryId: _subcategoryId, familyId: id),
      ),
    ];
  }
}

class _SpeciesCell extends StatelessWidget {
  const _SpeciesCell(this.species);

  final SpeciesRow species;

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;

    return Padding(
      padding: const EdgeInsets.symmetric(vertical: AppSpacing.xs),
      child: Row(
        spacing: AppSpacing.m,
        children: [
          ApiImage(path: species.imagePath, size: AppSizes.listImage),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  species.scientificName,
                  style: textTheme.labelLarge?.copyWith(fontStyle: FontStyle.italic),
                  overflow: TextOverflow.ellipsis,
                ),
                if (species.commonName case final name?)
                  Text(name, style: textTheme.bodySmall, overflow: TextOverflow.ellipsis),
              ],
            ),
          ),
        ],
      ),
    );
  }
}
