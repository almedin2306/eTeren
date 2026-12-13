import 'package:flutter_map/flutter_map.dart';
import 'package:latlong2/latlong.dart';
import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';

import '../core/app_config.dart';
import '../core/app_theme.dart';

/// OpenStreetMap with one optional marker. Without [onTap] it is a still preview.
class AppMap extends StatelessWidget {
  const AppMap({required this.center, required this.zoom, this.marker, this.onTap, super.key});

  static const _markerSize = 40.0;
  static const _maxZoom = 19.0;

  final LatLng center;
  final double zoom;
  final LatLng? marker;
  final ValueChanged<LatLng>? onTap;

  @override
  Widget build(BuildContext context) {
    final onTap = this.onTap;

    return FlutterMap(
      options: MapOptions(
        initialCenter: center,
        initialZoom: zoom,
        maxZoom: _maxZoom,
        interactionOptions: InteractionOptions(
          flags: onTap == null ? InteractiveFlag.none : InteractiveFlag.all & ~InteractiveFlag.rotate,
        ),
        onTap: onTap == null ? null : (_, point) => onTap(point),
      ),
      children: [
        TileLayer(urlTemplate: AppConfig.mapTilesUrl, userAgentPackageName: AppConfig.mapClientName),
        if (marker case final point?)
          MarkerLayer(
            markers: [
              Marker(
                point: point,
                width: _markerSize,
                height: _markerSize,
                // The tip of the pin, not its middle, stands on the point.
                alignment: Alignment.topCenter,
                child: const Icon(LucideIcons.mapPin, size: _markerSize, color: AppColors.primary),
              ),
            ],
          ),
        SimpleAttributionLayer.singleLink(text: '© OpenStreetMap contributors'),
      ],
    );
  }
}
