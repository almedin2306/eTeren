/// A failed request, with a message that can be shown to the user as it is.
class ApiException implements Exception {
  const ApiException(this.message, {this.fieldErrors = const {}, this.isNotFound = false});

  final String message;

  /// Validation messages of the server: field name in camelCase -> message shown under that field.
  final Map<String, String> fieldErrors;

  /// The record does not exist, for example because somebody else has deleted it.
  final bool isNotFound;

  @override
  String toString() => message;
}
