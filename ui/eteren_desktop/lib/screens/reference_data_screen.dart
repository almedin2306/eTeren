import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../core/api_exception.dart';
import '../core/app_section.dart';
import '../core/app_theme.dart';
import '../models/paged_result.dart';
import '../models/reference_item.dart';
import '../models/reference_table.dart';
import '../providers/paged_list_controller.dart';
import '../services/reference_service.dart';
import '../widgets/app_dialog.dart';
import '../widgets/paged_list_card.dart';
import '../widgets/reference_dropdown.dart';
import '../widgets/reference_form_dialog.dart';
import '../widgets/retry_banner.dart';
import '../widgets/search_field.dart';
import '../widgets/section_page.dart';

class ReferenceDataScreen extends StatefulWidget {
  const ReferenceDataScreen({super.key});

  @override
  State<ReferenceDataScreen> createState() => _ReferenceDataScreenState();
}

class _ReferenceDataScreenState extends State<ReferenceDataScreen> {
  ReferenceTable _table = ReferenceTable.values.first;

  @override
  Widget build(BuildContext context) {
    // The key gives every table its own state, so search, filter and page start from the beginning.
    return _ReferenceTableView(
      key: ValueKey(_table),
      table: _table,
      tableList: Card(
        clipBehavior: Clip.antiAlias,
        child: ListView(
          padding: const EdgeInsets.all(AppSpacing.s),
          children: [
            for (final table in ReferenceTable.values)
              ListTile(
                title: Text(table.title),
                selected: table == _table,
                onTap: () => setState(() => _table = table),
              ),
          ],
        ),
      ),
    );
  }
}

class _ReferenceTableView extends StatefulWidget {
  const _ReferenceTableView({required this.table, required this.tableList, super.key});

  final ReferenceTable table;
  final Widget tableList;

  @override
  State<_ReferenceTableView> createState() => _ReferenceTableViewState();
}

class _ReferenceTableViewState extends State<_ReferenceTableView> {
  late final ReferenceService _service = context.read<ReferenceService>();
  late final _list = PagedListController<ReferenceItem>(_loadPage);
  final _search = TextEditingController();

  /// Rows of the parent table, for the filter. Null while they are loading.
  List<ReferenceItem>? _parents;
  String? _parentsError;
  int? _parentId;

  ReferenceTable get _table => widget.table;

  @override
  void initState() {
    super.initState();
    _loadParents();
  }

  @override
  void dispose() {
    _list.dispose();
    _search.dispose();
    super.dispose();
  }

  Future<PagedResult<ReferenceItem>> _loadPage({required int page, required int pageSize, String? search}) =>
      _service.getPage(_table, page: page, pageSize: pageSize, search: search, parentId: _parentId);

  Future<void> _loadParents() async {
    final parent = _table.parent;
    if (parent == null) {
      return;
    }

    setState(() => _parentsError = null);
    try {
      final parents = await _service.getOptions(parent);
      if (mounted) {
        setState(() => _parents = parents);
      }
    } on ApiException catch (exception) {
      if (mounted) {
        setState(() => _parentsError = exception.message);
      }
    }
  }

  /// Why a new row cannot be added, or null when it can.
  String? get _addBlockedReason {
    final parent = _table.parent;
    if (parent == null) {
      return null;
    }
    if (_parentsError case final error?) {
      return error;
    }
    return switch (_parents) {
      null => 'Loading ${parent.title.toLowerCase()}...',
      [] => 'Add a ${parent.singular} first: every ${_table.singular} belongs to one.',
      _ => null,
    };
  }

  Future<void> _openForm({int? id}) async {
    final result = await showReferenceForm(context, _table, id: id, parentId: _parentId);
    if (result == null || !mounted) {
      return;
    }

    showMessage(context, result.message);
    if (id == null) {
      // Without search and filter the newest row is the first one.
      _search.clear();
      setState(() => _parentId = null);
      await _list.clearSearch();
    } else {
      await _list.reload();
    }
  }

  @override
  Widget build(BuildContext context) {
    final parent = _table.parent;
    final blockedReason = _addBlockedReason;

    return SectionPage(
      section: AppSection.referenceData,
      actions: [
        Tooltip(
          message: blockedReason ?? '',
          child: FilledButton.icon(
            onPressed: blockedReason == null ? _openForm : null,
            icon: const Icon(LucideIcons.plus),
            label: Text('Add ${_table.singular}'),
          ),
        ),
      ],
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          SizedBox(width: AppSizes.tableListWidth, child: widget.tableList),
          const SizedBox(width: AppSpacing.l),
          Expanded(
            child: PagedListCard<ReferenceItem>(
              controller: _list,
              emptyText: 'No ${_table.title.toLowerCase()} found.',
              onOpen: (item) => _openForm(id: item.id),
              toolbar: Column(
                crossAxisAlignment: CrossAxisAlignment.stretch,
                spacing: AppSpacing.m,
                children: [
                  Row(
                    spacing: AppSpacing.m,
                    children: [
                      Expanded(
                        child: SearchField(
                          controller: _search,
                          hint: 'Search ${_table.title.toLowerCase()}',
                          onChanged: _list.search,
                        ),
                      ),
                      if (parent != null)
                        Expanded(
                          child: ReferenceDropdown(
                            label: parent.singularCapitalized,
                            emptyLabel: 'All ${parent.title.toLowerCase()}',
                            options: _parents ?? const [],
                            value: _parentId,
                            onChanged: (id) {
                              setState(() => _parentId = id);
                              _list.showFirstPage();
                            },
                          ),
                        ),
                    ],
                  ),
                  if (_parentsError case final error?) RetryBanner(message: error, onRetry: _loadParents),
                ],
              ),
              columns: [
                ListColumn(
                  title: 'Name',
                  cell: (item) => Text(item.name, style: Theme.of(context).textTheme.labelLarge),
                ),
                if (parent != null)
                  ListColumn(title: parent.singularCapitalized, cell: (item) => Text(item.parentName ?? '')),
              ],
            ),
          ),
        ],
      ),
    );
  }
}
