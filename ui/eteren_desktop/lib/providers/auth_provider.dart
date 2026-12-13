import 'package:flutter/foundation.dart';

import '../core/api_client.dart';
import '../core/api_exception.dart';
import '../models/user.dart';

/// Who is logged in. Tokens are kept only in memory, so closing the application means logging in again.
class AuthProvider extends ChangeNotifier {
  AuthProvider(this._api) {
    _api.onSessionExpired = _onSessionExpired;
  }

  final ApiClient _api;

  User? _user;
  String? _sessionMessage;

  User? get user => _user;

  /// Why the user was returned to the login screen, if it was not their own logout.
  String? get sessionMessage => _sessionMessage;

  Future<void> login(String username, String password) async {
    final json = await _api.post('/api/auth/login', {'username': username, 'password': password});
    final user = User.fromJson(json['user'] as Json);
    _api.startSession(SessionTokens.fromJson(json));

    if (!user.canUseDesktop) {
      // The password was correct, so the server has opened a session; it is closed at once.
      await _closeSession();
      throw const ApiException(
        'This application is for administrators and researchers. Use the eTeren mobile app with this account.',
      );
    }

    _user = user;
    _sessionMessage = null;
    notifyListeners();
  }

  Future<void> logout() async {
    await _closeSession();
    _user = null;
    _sessionMessage = null;
    notifyListeners();
  }

  /// Returns the message of the server, which is the same whether the address has an account or not.
  Future<String> requestPasswordReset(String email) async {
    final json = await _api.post('/api/auth/forgot-password', {'email': email});
    return json['message'] as String;
  }

  Future<String> resetPassword({
    required String email,
    required String code,
    required String newPassword,
    required String confirmation,
  }) async {
    final json = await _api.post('/api/auth/reset-password', {
      'email': email,
      'code': code,
      'newPassword': newPassword,
      'newPasswordConfirmation': confirmation,
    });
    return json['message'] as String;
  }

  Future<void> _closeSession() async {
    try {
      await _api.post('/api/auth/logout');
    } on ApiException catch (exception) {
      // The user leaves even when the server cannot be reached; the session then ends when it expires.
      debugPrint('Logout on the server failed: $exception');
    } finally {
      _api.endSession();
    }
  }

  void _onSessionExpired(String message) {
    _user = null;
    _sessionMessage = message;
    notifyListeners();
  }
}
