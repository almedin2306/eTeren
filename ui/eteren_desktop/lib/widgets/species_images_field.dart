import 'package:file_picker/file_picker.dart';
import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';

import '../core/app_theme.dart';
import '../models/species.dart';
import '../providers/species_images_editor.dart';
import 'api_image.dart';

/// Thumbnails of a species: one is primary, the others can be made primary or removed, and new ones are added.
class SpeciesImagesField extends StatelessWidget {
  const SpeciesImagesField({
    required this.editor,
    required this.speciesId,
    required this.onPicked,
    required this.onChanged,
    super.key,
  });

  final SpeciesImagesEditor editor;

  /// Null while the species is not saved; then every image is still on the disk.
  final int? speciesId;

  /// Called with the files that the user has picked.
  final ValueChanged<List<PlatformFile>> onPicked;

  /// Called when an image is removed or made primary.
  final VoidCallback onChanged;

  Future<void> _pick(BuildContext context) async {
    final files = await FilePicker.pickFiles(
      type: FileType.custom,
      allowedExtensions: ['jpg', 'jpeg', 'png'],
      // The form cannot be closed behind the open dialog.
      windowsOptions: const WindowsOptions(lockParentWindow: true),
    );
    if (context.mounted && files.isNotEmpty) {
      onPicked(files);
    }
  }

  void _change(VoidCallback change) {
    change();
    onChanged();
  }

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;

    return ListenableBuilder(
      listenable: editor,
      builder: (context, _) => Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        spacing: AppSpacing.s,
        children: [
          Text('Images', style: textTheme.labelLarge),
          Wrap(
            spacing: AppSpacing.s,
            runSpacing: AppSpacing.s,
            children: [for (final image in editor.images) _buildThumbnail(image), _buildUploadButton(context)],
          ),
          if (editor.error case final error?) Text(error, style: textTheme.bodySmall?.copyWith(color: AppColors.error)),
        ],
      ),
    );
  }

  Widget _buildThumbnail(EditedImage image) {
    final isPrimary = image == editor.primary;

    return Stack(
      children: [
        if (image.bytes case final bytes?)
          ClipRRect(
            borderRadius: BorderRadius.circular(AppSizes.controlRadius),
            child: Image.memory(
              bytes,
              width: AppSizes.thumbnail,
              height: AppSizes.thumbnail,
              fit: BoxFit.cover,
              cacheWidth: AppSizes.thumbnail.toInt() * 2,
            ),
          )
        else
          ApiImage(path: speciesImagePath(speciesId!, image.id!), size: AppSizes.thumbnail),
        if (isPrimary)
          const Positioned(left: AppSpacing.xs, top: AppSpacing.xs, child: _PrimaryBadge())
        else
          Positioned(
            left: AppSpacing.xs,
            bottom: AppSpacing.xs,
            child: _ImageButton(
              icon: LucideIcons.star,
              tooltip: 'Make primary',
              onPressed: () => _change(() => editor.makePrimary(image)),
            ),
          ),
        Positioned(
          right: AppSpacing.xs,
          bottom: AppSpacing.xs,
          child: _ImageButton(
            icon: LucideIcons.trash2,
            tooltip: 'Remove image',
            onPressed: () => _change(() => editor.remove(image)),
          ),
        ),
      ],
    );
  }

  Widget _buildUploadButton(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;
    final full = editor.isFull;

    return SizedBox(
      width: AppSizes.uploadWidth,
      height: AppSizes.thumbnail,
      child: OutlinedButton(
        style: OutlinedButton.styleFrom(
          padding: const EdgeInsets.all(AppSpacing.s),
          shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(AppSizes.controlRadius)),
          side: const BorderSide(color: AppColors.border),
        ),
        onPressed: full ? null : () => _pick(context),
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            const Icon(LucideIcons.upload),
            const Text('Upload image'),
            Text(
              full ? 'At most ${SpeciesImagesEditor.maxImages} images' : 'JPG or PNG, max 10 MB',
              style: textTheme.bodySmall,
              textAlign: TextAlign.center,
            ),
          ],
        ),
      ),
    );
  }
}

class _PrimaryBadge extends StatelessWidget {
  const _PrimaryBadge();

  @override
  Widget build(BuildContext context) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: AppSpacing.s, vertical: AppSpacing.xs),
      decoration: BoxDecoration(color: AppColors.text, borderRadius: BorderRadius.circular(AppSizes.controlRadius)),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        spacing: AppSpacing.xs,
        children: [
          const Icon(LucideIcons.star, size: AppSizes.smallIcon, color: AppColors.star),
          Text('Primary', style: Theme.of(context).textTheme.bodySmall?.copyWith(color: AppColors.card)),
        ],
      ),
    );
  }
}

class _ImageButton extends StatelessWidget {
  const _ImageButton({required this.icon, required this.tooltip, required this.onPressed});

  final IconData icon;
  final String tooltip;
  final VoidCallback onPressed;

  @override
  Widget build(BuildContext context) {
    return Tooltip(
      message: tooltip,
      child: Material(
        color: AppColors.card,
        shape: const CircleBorder(),
        clipBehavior: Clip.antiAlias,
        child: InkWell(
          onTap: onPressed,
          child: Padding(
            padding: const EdgeInsets.all(AppSpacing.xs),
            child: Icon(icon, size: AppSizes.smallIcon),
          ),
        ),
      ),
    );
  }
}
