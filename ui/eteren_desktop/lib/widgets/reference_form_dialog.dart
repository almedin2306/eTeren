import 'package:latlong2/latlong.dart';
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../core/api_exception.dart';
import '../core/app_theme.dart';
import '../core/form_submission.dart';
import '../core/validators.dart';
import '../models/details.dart';
import '../models/reference_item.dart';
import '../models/reference_table.dart';
import '../services/reference_service.dart';
import 'app_dialog.dart';
import 'app_text_field.dart';
import 'delete_action.dart';
import 'form_lock.dart';
import 'location_field.dart';
import 'message_banner.dart';
import 'reference_dropdown.dart';

/// What was done in the form: the saved row, or null when the row was deleted.
typedef ReferenceFormResult = ({ReferenceItem? saved, String message});

/// Opens the form for a new row, or for the row with the given [id]. Returns null when it is closed without saving.
Future<ReferenceFormResult?> showReferenceForm(BuildContext context, ReferenceTable table, {int? id, int? parentId}) =>
    showDialog<ReferenceFormResult>(
      context: context,
      // A click next to the dialog must not throw away what was typed.
      barrierDismissible: false,
      builder: (_) => _ReferenceFormDialog(table: table, id: id, parentId: parentId),
    );

class _ReferenceFormDialog extends StatefulWidget {
  const _ReferenceFormDialog({required this.table, required this.id, required this.parentId});

  final ReferenceTable table;
  final int? id;

  /// The parent that is chosen at the start, for a new row.
  final int? parentId;

  @override
  State<_ReferenceFormDialog> createState() => _ReferenceFormDialogState();
}

class _ReferenceFormDialogState extends State<_ReferenceFormDialog> with FormSubmission {
  final _name = TextEditingController();

  List<ReferenceItem> _parents = const [];
  late int? _parentId = widget.parentId;
  LatLng? _location;
  String _savedName = '';
  String? _deleteBlockedReason;

  bool _loading = true;
  String? _loadError;

  ReferenceTable get _table => widget.table;
  bool get _isNew => widget.id == null;

  @override
  void initState() {
    super.initState();
    _load();
  }

  @override
  void dispose() {
    _name.dispose();
    super.dispose();
  }

  Future<void> _load() async {
    final service = context.read<ReferenceService>();
    final id = widget.id;
    final parent = _table.parent;

    try {
      final answers = await Future.wait<Object?>([
        if (id != null) service.getDetails(_table, id),
        if (parent != null) service.getOptions(parent),
      ]);
      if (!mounted) {
        return;
      }

      setState(() {
        _parents = answers.whereType<List<ReferenceItem>>().firstOrNull ?? const [];
        if (answers.whereType<Details<ReferenceItem>>().firstOrNull case final details?) {
          _savedName = details.item.name;
          _name.text = details.item.name;
          _parentId = details.item.parentId;
          _location = details.item.location;
          _deleteBlockedReason = details.deleteBlockedReason;
        }
        // The parent that was chosen in the filter may have been deleted in the meantime.
        if (!_parents.any((parent) => parent.id == _parentId)) {
          _parentId = null;
        }
        _loading = false;
      });
    } on ApiException catch (exception) {
      if (mounted) {
        setState(() {
          _loadError = exception.message;
          _loading = false;
        });
      }
    }
  }

  Future<void> _save() => submit(() async {
    final saved = await context.read<ReferenceService>().save(
      _table,
      id: widget.id,
      name: _name.text.trim(),
      parentId: _parentId,
      location: _location,
    );
    _close(saved, '${_table.singularCapitalized} "${saved.name}" has been ${_isNew ? 'added' : 'saved'}.');
  });

  Future<void> _delete() async {
    final confirmed = await confirmAction(
      context,
      title: 'Delete ${_table.singular}?',
      message: '"$_savedName" will be deleted permanently. This cannot be undone.',
      confirmLabel: 'Delete',
    );
    if (!confirmed || !mounted) {
      return;
    }

    await run(() async {
      await context.read<ReferenceService>().delete(_table, widget.id!);
      _close(null, '${_table.singularCapitalized} "$_savedName" has been deleted.');
    });
  }

  void _close(ReferenceItem? saved, String message) {
    if (mounted) {
      Navigator.of(context).pop((saved: saved, message: message));
    }
  }

  @override
  Widget build(BuildContext context) {
    final ready = !_loading && _loadError == null && !submitting;

    return AppDialog(
      title: '${_isNew ? 'Add' : 'Edit'} ${_table.singular}',
      subtitle: 'Fields marked * are required.',
      canClose: !submitting,
      actions: [
        if (!_isNew && !_loading && _loadError == null)
          Expanded(
            child: DeleteAction(blockedReason: _deleteBlockedReason, onPressed: ready ? _delete : null),
          ),
        TextButton(onPressed: submitting ? null : () => Navigator.of(context).pop(), child: const Text('Cancel')),
        FilledButton(onPressed: ready ? _save : null, child: Text(submitting ? 'Please wait...' : 'Save')),
      ],
      child: FormLock(locked: submitting, child: _buildContent()),
    );
  }

  Widget _buildContent() {
    if (_loading) {
      return const Center(child: CircularProgressIndicator());
    }
    if (_loadError case final error?) {
      return MessageBanner.error(error);
    }

    final parent = _table.parent;
    return Form(
      key: formKey,
      onChanged: clearServerErrors,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        spacing: AppSpacing.m,
        children: [
          if (formError case final message?) MessageBanner.error(message),
          AppTextField(
            label: 'Name *',
            controller: _name,
            autofocus: true,
            onSubmitted: _save,
            validator: (value) => Validators.referenceName(value) ?? serverError('name'),
          ),
          if (parent != null)
            ReferenceDropdown(
              label: '${parent.singularCapitalized} *',
              options: _parents,
              value: _parentId,
              onChanged: (id) => setState(() => _parentId = id),
              validator: (value) =>
                  (value == null ? 'Select a ${parent.singular} from the list.' : null) ??
                  serverError(_table.parentIdField),
            ),
          if (_table.hasLocation)
            LocationField(
              label: 'Location *',
              value: _location,
              onChanged: (location) => _location = location,
              validator: (value) =>
                  (value == null ? 'Pick the location of the ${_table.singular} on the map.' : null) ??
                  serverError('latitude') ??
                  serverError('longitude'),
            ),
        ],
      ),
    );
  }
}
