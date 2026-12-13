import '../core/api_client.dart';

/// A record opened for editing. [deleteBlockedReason] is null when it can be deleted.
class Details<T> {
  Details.fromJson(Json json, T Function(Json) readItem)
    : item = readItem(json['item'] as Json),
      deleteBlockedReason = json['deleteBlockedReason'] as String?;

  final T item;
  final String? deleteBlockedReason;
}
