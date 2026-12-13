import 'dart:convert';

/// Checks of one form field with the same rules and messages as in the API. Null means that the value is valid.
abstract final class Validators {
  static final _email = RegExp(r'^[A-Za-z0-9_%+\-]+(\.[A-Za-z0-9_%+\-]+)*@[A-Za-z0-9\-]+(\.[A-Za-z0-9\-]+)+$');
  static final _password = RegExp(r'^(?=.*\p{L})(?=.*[0-9]).{8,50}$', unicode: true);
  static final _resetCode = RegExp(r'^[A-Za-z0-9]{8}$');

  // BCrypt uses only the first 72 bytes of a password.
  static const _passwordMaxBytes = 72;

  static const _referenceNameMaxLength = 100;
  static const _speciesNameMaxLength = 150;
  static const _descriptionMaxLength = 2000;

  static String? required(String? value, String message) => value == null || value.trim().isEmpty ? message : null;

  static String? referenceName(String? value) {
    final length = value?.trim().length ?? 0;
    return length == 0 || length > _referenceNameMaxLength ? 'Enter a name of 1 to 100 characters.' : null;
  }

  static String? scientificName(String? value) {
    final length = value?.trim().length ?? 0;
    return length == 0 || length > _speciesNameMaxLength
        ? 'Enter a scientific name of 1 to 150 characters, for example Saga pedo.'
        : null;
  }

  static String? commonName(String? value) => _maxLength(value, _speciesNameMaxLength);

  static String? description(String? value) => _maxLength(value, _descriptionMaxLength);

  static String? _maxLength(String? value, int limit) =>
      (value?.length ?? 0) > limit ? 'Enter at most $limit characters.' : null;

  static String? email(String? value) =>
      _email.hasMatch(value?.trim() ?? '') ? null : 'Enter an e-mail address in the format name@example.com.';

  static String? resetCode(String? value) =>
      _resetCode.hasMatch(value?.trim() ?? '') ? null : 'Enter the 8-character code from the e-mail.';

  static String? newPassword(String? value) {
    final password = value ?? '';
    if (!_password.hasMatch(password)) {
      return 'Enter 8 to 50 characters with at least one letter and one digit.';
    }
    return utf8.encode(password).length > _passwordMaxBytes
        ? 'Enter a shorter password; letters such as š, č and ž count as two characters, up to 72 in total.'
        : null;
  }

  static String? passwordConfirmation(String? value, String password) {
    if (value == null || value.isEmpty) {
      return 'Enter the new password again.';
    }
    return value == password ? null : 'The password and the confirmation do not match.';
  }
}
