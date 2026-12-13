import '../core/api_client.dart';

/// Role names, the same as in the API.
abstract final class Roles {
  static const admin = 'Admin';
  static const researcher = 'Researcher';
}

class User {
  User.fromJson(Json json)
    : firstName = json['firstName'] as String,
      lastName = json['lastName'] as String,
      roles = (json['roles'] as List<dynamic>).cast<String>();

  final String firstName;
  final String lastName;
  final List<String> roles;

  String get fullName => '$firstName $lastName';

  String get initials => '${firstName[0]}${lastName[0]}'.toUpperCase();

  bool get isAdmin => roles.contains(Roles.admin);

  bool get canUseDesktop => isAdmin || roles.contains(Roles.researcher);
}
