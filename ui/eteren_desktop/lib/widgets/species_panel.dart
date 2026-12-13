import 'package:file_picker/file_picker.dart';
import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../core/api_exception.dart';
import '../core/app_theme.dart';
import '../core/form_submission.dart';
import '../core/validators.dart';
import '../models/reference_item.dart';
import '../models/reference_table.dart';
import '../models/taxonomy.dart';
import '../providers/species_images_editor.dart';
import '../providers/unsaved_changes.dart';
import '../services/species_service.dart';
import 'app_dialog.dart';
import 'app_text_field.dart';
import 'delete_action.dart';
import 'form_lock.dart';
import 'message_banner.dart';
import 'reference_dropdown.dart';
import 'reference_form_dialog.dart';
import 'species_images_field.dart';

/// The side panel in which a species is added or edited.
class SpeciesPanel extends StatefulWidget {
  const SpeciesPanel({
    required this.speciesId,
    required this.taxonomy,
    required this.reloadTaxonomy,
    required this.addGenus,
    required this.onStored,
    required this.onDone,
    required this.onClose,
    super.key,
  });

  /// Null for a new species.
  final int? speciesId;

  final Taxonomy taxonomy;

  /// Reads the taxonomy again, when a species has a genus that is not in this copy.
  final Future<Taxonomy> Function() reloadTaxonomy;

  /// Called after a genus was added here; returns the taxonomy with it.
  final Future<Taxonomy> Function(ReferenceItem genus) addGenus;

  /// Called when the species is stored but the panel stays open, because some of its images could not be sent.
  final VoidCallback onStored;

  /// Called with a message when everything is saved or the species is deleted.
  final ValueChanged<String> onDone;

  final VoidCallback onClose;

  @override
  State<SpeciesPanel> createState() => _SpeciesPanelState();
}

class _SpeciesPanelState extends State<SpeciesPanel> with FormSubmission {
  late final SpeciesService _service = context.read<SpeciesService>();
  late final UnsavedChanges _unsavedChanges = context.read<UnsavedChanges>();

  final _scientificName = TextEditingController();
  final _commonName = TextEditingController();
  final _description = TextEditingController();
  final _images = SpeciesImagesEditor();

  late int? _id = widget.speciesId;
  int? _categoryId;
  int? _subcategoryId;
  int? _familyId;
  int? _genusId;
  bool _isSensitive = false;

  String _savedName = '';
  String? _deleteBlockedReason;

  late bool _loading = _id != null;
  String? _loadError;

  @override
  void initState() {
    super.initState();
    if (_id case final id?) {
      _load(id);
    }
  }

  @override
  void dispose() {
    _scientificName.dispose();
    _commonName.dispose();
    _description.dispose();
    _images.dispose();
    super.dispose();
  }

  void _markChanged() => _unsavedChanges.exist = true;

  /// While a request runs the panel must stay open: its answer belongs to this species and not to the next one.
  @override
  Future<bool> run(Future<void> Function() action) async {
    if (submitting) {
      return false;
    }

    _unsavedChanges.saving = true;
    try {
      return await super.run(action);
    } finally {
      _unsavedChanges.saving = false;
    }
  }

  Future<void> _load(int id) async {
    try {
      final details = await _service.getDetails(id);
      if (!mounted) {
        return;
      }
      final species = details.item;

      // Somebody may have added the genus after the taxonomy was read.
      final taxonomy = widget.taxonomy.hasGenus(species.genusId) ? widget.taxonomy : await widget.reloadTaxonomy();
      if (!mounted) {
        return;
      }

      _savedName = species.scientificName;
      _scientificName.text = species.scientificName;
      _commonName.text = species.commonName ?? '';
      _description.text = species.description ?? '';
      _images.load(species.images);
      setState(() {
        _isSensitive = species.isSensitive;
        _deleteBlockedReason = details.deleteBlockedReason;
        _selectGenus(species.genusId, taxonomy);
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

  // A choice on one level sets the levels above it and clears the levels below that no longer belong to it.

  void _selectCategory(int id, Taxonomy taxonomy) {
    _categoryId = id;
    if (_subcategoryId case final subcategoryId? when taxonomy.parentOf(taxonomy.subcategories, subcategoryId) != id) {
      _subcategoryId = _familyId = _genusId = null;
    }
  }

  void _selectSubcategory(int id, Taxonomy taxonomy) {
    _subcategoryId = id;
    _categoryId = taxonomy.parentOf(taxonomy.subcategories, id);
    if (_familyId case final familyId? when taxonomy.parentOf(taxonomy.families, familyId) != id) {
      _familyId = _genusId = null;
    }
  }

  void _selectFamily(int id, Taxonomy taxonomy) {
    _familyId = id;
    _selectSubcategory(taxonomy.parentOf(taxonomy.families, id), taxonomy);
    if (_genusId case final genusId? when taxonomy.parentOf(taxonomy.genera, genusId) != id) {
      _genusId = null;
    }
  }

  void _selectGenus(int id, Taxonomy taxonomy) {
    _genusId = id;
    _selectFamily(taxonomy.parentOf(taxonomy.genera, id), taxonomy);
  }

  Future<void> _addGenus() async {
    final result = await showReferenceForm(context, ReferenceTable.genera, parentId: _familyId);
    final genus = result?.saved;
    if (genus == null || !mounted) {
      return;
    }

    showMessage(context, result!.message);
    await run(() async {
      final taxonomy = await widget.addGenus(genus);
      if (mounted) {
        setState(() => _selectGenus(genus.id, taxonomy));
        _markChanged();
      }
    });
  }

  /// Reading large files takes a while, and the form must not be saved or left before they are in it.
  Future<void> _addImages(List<PlatformFile> files) => run(() async {
    await _images.add(files);
    if (_images.changed) {
      _markChanged();
    }
  });

  Future<void> _save() => submit(() async {
    final isNew = widget.speciesId == null;
    final species = await _service.save(
      id: _id,
      scientificName: _scientificName.text.trim(),
      commonName: _commonName.text.trim(),
      genusId: _genusId!,
      description: _description.text.trim(),
      isSensitive: _isSensitive,
    );
    _id = species.id;
    _savedName = species.scientificName;

    try {
      await _images.save(_service, species.id);
    } on ApiException catch (exception) {
      widget.onStored();
      final reason = exception.fieldErrors.values.firstOrNull ?? exception.message;
      throw ApiException('The species is saved, but not all of its images: $reason Click Save to try again.');
    }

    widget.onDone('Species "$_savedName" has been ${isNew ? 'added' : 'saved'}.');
  });

  Future<void> _delete() async {
    final confirmed = await confirmAction(
      context,
      title: 'Delete species?',
      message: '"$_savedName" and its images will be deleted permanently. This cannot be undone.',
      confirmLabel: 'Delete',
    );
    if (!confirmed || !mounted) {
      return;
    }

    await run(() async {
      await _service.delete(_id!);
      widget.onDone('Species "$_savedName" has been deleted.');
    });
  }

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;

    return Card(
      clipBehavior: Clip.antiAlias,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Padding(
            padding: const EdgeInsets.fromLTRB(AppSpacing.l, AppSpacing.m, AppSpacing.m, AppSpacing.m),
            child: Row(
              children: [
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(_id == null ? 'Add species' : 'Edit species', style: textTheme.titleLarge),
                      Text('Changes appear in the mobile catalog immediately.', style: textTheme.bodySmall),
                    ],
                  ),
                ),
                IconButton(
                  tooltip: 'Close',
                  icon: const Icon(LucideIcons.x),
                  onPressed: submitting ? null : widget.onClose,
                ),
              ],
            ),
          ),
          const Divider(),
          Expanded(
            child: FormLock(locked: submitting, child: _buildContent(context)),
          ),
          const Divider(),
          Padding(padding: const EdgeInsets.all(AppSpacing.m), child: _buildActions()),
        ],
      ),
    );
  }

  Widget _buildActions() {
    final ready = !_loading && _loadError == null && !submitting;

    return Row(
      spacing: AppSpacing.s,
      children: [
        if (_id != null && !_loading && _loadError == null)
          Expanded(
            child: DeleteAction(blockedReason: _deleteBlockedReason, onPressed: ready ? _delete : null),
          )
        else
          const Spacer(),
        TextButton(onPressed: submitting ? null : widget.onClose, child: const Text('Cancel')),
        FilledButton(onPressed: ready ? _save : null, child: Text(submitting ? 'Please wait...' : 'Save')),
      ],
    );
  }

  Widget _buildContent(BuildContext context) {
    if (_loading) {
      return const Center(child: CircularProgressIndicator());
    }
    if (_loadError case final error?) {
      return Padding(
        padding: const EdgeInsets.all(AppSpacing.l),
        child: Align(alignment: Alignment.topCenter, child: MessageBanner.error(error)),
      );
    }

    return SingleChildScrollView(
      padding: const EdgeInsets.all(AppSpacing.l),
      child: Form(
        key: formKey,
        onChanged: () {
          clearServerErrors();
          _markChanged();
        },
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          spacing: AppSpacing.m,
          children: [
            if (formError case final message?) MessageBanner.error(message),
            _buildPair(
              AppTextField(
                label: 'Scientific name *',
                controller: _scientificName,
                style: Theme.of(context).textTheme.bodyLarge?.copyWith(fontStyle: FontStyle.italic),
                validator: (value) => Validators.scientificName(value) ?? serverError('scientificName'),
              ),
              AppTextField(
                label: 'Common name',
                controller: _commonName,
                validator: (value) => Validators.commonName(value) ?? serverError('commonName'),
              ),
            ),
            ..._buildTaxonomy(),
            AppTextField(
              label: 'Description',
              controller: _description,
              maxLines: 4,
              validator: (value) => Validators.description(value) ?? serverError('description'),
            ),
            Card(
              child: SwitchListTile(
                shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(AppSizes.cardRadius)),
                title: Text('Sensitive species', style: Theme.of(context).textTheme.labelLarge),
                subtitle: const Text('Exact locations are hidden from the public and shown rounded to about 10 km.'),
                value: _isSensitive,
                onChanged: (value) {
                  setState(() => _isSensitive = value);
                  _markChanged();
                },
              ),
            ),
            SpeciesImagesField(editor: _images, speciesId: _id, onPicked: _addImages, onChanged: _markChanged),
          ],
        ),
      ),
    );
  }

  List<Widget> _buildTaxonomy() {
    final taxonomy = widget.taxonomy;

    return [
      _buildPair(
        ReferenceDropdown(
          label: 'Category *',
          options: taxonomy.categories,
          value: _categoryId,
          onChanged: (id) => setState(() => _selectCategory(id!, taxonomy)),
          validator: (value) => value == null ? 'Select a category.' : null,
        ),
        ReferenceDropdown(
          label: 'Subcategory *',
          options: taxonomy.subcategoriesOf(_categoryId),
          value: _subcategoryId,
          onChanged: (id) => setState(() => _selectSubcategory(id!, taxonomy)),
          validator: (value) => value == null ? 'Select a subcategory.' : null,
        ),
      ),
      _buildPair(
        ReferenceDropdown(
          label: 'Family *',
          options: taxonomy.familiesOf(categoryId: _categoryId, subcategoryId: _subcategoryId),
          value: _familyId,
          onChanged: (id) => setState(() => _selectFamily(id!, taxonomy)),
          validator: (value) => value == null ? 'Select a family.' : null,
        ),
        Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          spacing: AppSpacing.s,
          children: [
            Expanded(
              child: ReferenceDropdown(
                label: 'Genus *',
                helperText: 'Missing? Add it with +',
                options: taxonomy.generaOf(categoryId: _categoryId, subcategoryId: _subcategoryId, familyId: _familyId),
                value: _genusId,
                onChanged: (id) => setState(() => _selectGenus(id!, taxonomy)),
                validator: (value) => (value == null ? 'Select a genus.' : null) ?? serverError('genusId'),
              ),
            ),
            IconButton.filledTonal(
              tooltip: 'Add genus',
              style: IconButton.styleFrom(
                shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(AppSizes.controlRadius)),
                fixedSize: const Size.square(AppSizes.buttonHeight),
              ),
              icon: const Icon(LucideIcons.plus),
              onPressed: submitting ? null : _addGenus,
            ),
          ],
        ),
      ),
    ];
  }

  static Widget _buildPair(Widget left, Widget right) => Row(
    crossAxisAlignment: CrossAxisAlignment.start,
    spacing: AppSpacing.m,
    children: [
      Expanded(child: left),
      Expanded(child: right),
    ],
  );
}
