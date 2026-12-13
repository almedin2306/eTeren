import 'package:latlong2/latlong.dart';

import '../core/api_client.dart';
import 'reference_table.dart';

/// One row of any reference table.
class ReferenceItem {
  ReferenceItem.fromJson(Json json, ReferenceTable table)
    : id = json['id'] as int,
      name = json['name'] as String,
      parentId = json[table.parentIdField] as int?,
      parentName = json[table.parentNameField] as String?,
      location = table.hasLocation
          ? LatLng((json['latitude'] as num).toDouble(), (json['longitude'] as num).toDouble())
          : null;

  final int id;
  final String name;
  final int? parentId;
  final String? parentName;
  final LatLng? location;
}
