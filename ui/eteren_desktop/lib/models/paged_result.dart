import '../core/api_client.dart';

class PagedResult<T> {
  const PagedResult({required this.items, required this.totalCount});

  PagedResult.fromJson(Json json, T Function(Json) readItem)
    : items = [for (final item in json['items'] as List<dynamic>) readItem(item as Json)],
      totalCount = json['totalCount'] as int;

  final List<T> items;
  final int totalCount;
}
