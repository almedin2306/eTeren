import 'package:latlong2/latlong.dart';
import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';

import '../core/app_theme.dart';
import 'app_dialog.dart';
import 'app_map.dart';

/// The middle of Bosnia and Herzegovina, shown while no location is chosen.
const _defaultCenter = LatLng(44.0, 17.8);
const _countryZoom = 7.0;
const _cityZoom = 11.0;

String _format(LatLng point) {
  final latitude = '${point.latitude.abs().toStringAsFixed(4)}° ${point.latitude < 0 ? 'S' : 'N'}';
  final longitude = '${point.longitude.abs().toStringAsFixed(4)}° ${point.longitude < 0 ? 'W' : 'E'}';
  return '$latitude, $longitude';
}

/// Form field for a location. It is picked on a map; coordinates are never typed.
class LocationField extends StatelessWidget {
  const LocationField({
    required this.label,
    required this.value,
    required this.onChanged,
    required this.validator,
    super.key,
  });

  final String label;
  final LatLng? value;
  final ValueChanged<LatLng> onChanged;
  final FormFieldValidator<LatLng> validator;

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;

    return FormField<LatLng>(
      initialValue: value,
      autovalidateMode: AutovalidateMode.onUserInteractionIfError,
      validator: validator,
      builder: (field) {
        final point = field.value;

        Future<void> pick() async {
          final picked = await showDialog<LatLng>(
            context: context,
            builder: (_) => _LocationPickerDialog(initial: point),
          );
          if (picked != null) {
            field.didChange(picked);
            onChanged(picked);
          }
        }

        return Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Text(label, style: textTheme.labelLarge),
            const SizedBox(height: AppSpacing.s),
            Card(
              clipBehavior: Clip.antiAlias,
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.stretch,
                children: [
                  SizedBox(
                    height: AppSizes.mapPreviewHeight,
                    child: Stack(
                      children: [
                        AppMap(
                          // The map keeps its first centre, so another location needs a new map.
                          key: ValueKey(point),
                          center: point ?? _defaultCenter,
                          zoom: point == null ? _countryZoom : _cityZoom,
                          marker: point,
                        ),
                        Positioned(
                          right: AppSpacing.m,
                          bottom: AppSpacing.xl,
                          child: FilledButton.tonalIcon(
                            onPressed: pick,
                            icon: const Icon(LucideIcons.mapPinned),
                            label: const Text('Pick on map'),
                          ),
                        ),
                      ],
                    ),
                  ),
                  Padding(
                    padding: const EdgeInsets.all(AppSpacing.m),
                    child: Row(
                      children: [
                        const Icon(LucideIcons.mapPin, color: AppColors.primary),
                        const SizedBox(width: AppSpacing.s),
                        Text(point == null ? 'No location chosen' : _format(point)),
                      ],
                    ),
                  ),
                ],
              ),
            ),
            if (field.errorText case final error?)
              Padding(
                padding: const EdgeInsets.only(left: AppSpacing.m, top: AppSpacing.s),
                child: Text(error, style: textTheme.bodySmall?.copyWith(color: AppColors.error)),
              ),
          ],
        );
      },
    );
  }
}

class _LocationPickerDialog extends StatefulWidget {
  const _LocationPickerDialog({required this.initial});

  final LatLng? initial;

  @override
  State<_LocationPickerDialog> createState() => _LocationPickerDialogState();
}

class _LocationPickerDialogState extends State<_LocationPickerDialog> {
  late LatLng? _point = widget.initial;

  @override
  Widget build(BuildContext context) {
    final point = _point;

    return AppDialog(
      title: 'Pick a location',
      subtitle: 'Click the map to place the pin. Use the mouse wheel to zoom.',
      width: AppSizes.mapDialogWidth,
      actions: [
        Expanded(child: Text(point == null ? 'No location chosen' : _format(point))),
        TextButton(onPressed: () => Navigator.of(context).pop(), child: const Text('Cancel')),
        FilledButton(
          onPressed: point == null ? null : () => Navigator.of(context).pop(point),
          child: const Text('Use this location'),
        ),
      ],
      child: SizedBox(
        height: AppSizes.mapPickerHeight,
        child: AppMap(
          center: widget.initial ?? _defaultCenter,
          zoom: widget.initial == null ? _countryZoom : _cityZoom,
          marker: point,
          onTap: (tapped) => setState(() => _point = tapped),
        ),
      ),
    );
  }
}
