import 'package:latlong2/latlong.dart';

import '../core/api_client.dart';
import '../models/details.dart';
import '../models/paged_result.dart';
import '../models/reference_item.dart';
import '../models/reference_table.dart';

class ReferenceService {
  const ReferenceService(this._api);

  /// The largest page the API returns.
  static const _maxPageSize = 100;

  final ApiClient _api;

  Future<PagedResult<ReferenceItem>> getPage(
    ReferenceTable table, {
    required int page,
    required int pageSize,
    String? search,
    int? parentId,
    bool sortByName = false,
  }) async {
    final json = await _api.get(
      table.path,
      query: {
        'page': page,
        'pageSize': pageSize,
        'search': search,
        if (table.parent != null) table.parentIdField: parentId,
        if (sortByName) 'sortBy': 'Name',
      },
    );
    return PagedResult.fromJson(json, (item) => ReferenceItem.fromJson(item, table));
  }

  /// All rows in alphabetical order, for a dropdown.
  Future<List<ReferenceItem>> getOptions(ReferenceTable table) async {
    Future<PagedResult<ReferenceItem>> load(int page) =>
        getPage(table, page: page, pageSize: _maxPageSize, sortByName: true);

    final first = await load(1);
    final pageCount = (first.totalCount / _maxPageSize).ceil();
    final others = await Future.wait([for (var page = 2; page <= pageCount; page++) load(page)]);
    return [...first.items, for (final page in others) ...page.items];
  }

  Future<Details<ReferenceItem>> getDetails(ReferenceTable table, int id) async {
    final json = await _api.get('${table.path}/$id');
    return Details.fromJson(json, (item) => ReferenceItem.fromJson(item, table));
  }

  /// Creates a row, or changes the one with the given [id].
  Future<ReferenceItem> save(
    ReferenceTable table, {
    required String name,
    int? id,
    int? parentId,
    LatLng? location,
  }) async {
    final body = {
      'name': name,
      if (table.parent != null) table.parentIdField: parentId,
      if (table.hasLocation) ...{'latitude': location?.latitude, 'longitude': location?.longitude},
    };
    final json = id == null ? await _api.post(table.path, body) : await _api.put('${table.path}/$id', body);
    return ReferenceItem.fromJson(json, table);
  }

  Future<void> delete(ReferenceTable table, int id) => _api.delete('${table.path}/$id');
}
