import 'dart:async';
import 'dart:convert';
import 'dart:io';

import 'package:http/http.dart' as http;
import 'package:http_parser/http_parser.dart';

import 'api_exception.dart';

typedef Json = Map<String, dynamic>;

class SessionTokens {
  const SessionTokens({required this.accessToken, required this.refreshToken});

  SessionTokens.fromJson(Json json)
    : accessToken = json['accessToken'] as String,
      refreshToken = json['refreshToken'] as String;

  final String accessToken;
  final String refreshToken;
}

/// The only class that talks to the API. It adds the access token, renews it when it has expired, and turns every
/// failure into an [ApiException].
class ApiClient {
  ApiClient(this._http, {required String baseUrl}) : _baseUri = Uri.parse(baseUrl);

  static const _timeout = Duration(seconds: 30);
  static const _sessionExpiredMessage = 'Your session has expired. Log in again.';

  final http.Client _http;
  final Uri _baseUri;

  SessionTokens? _tokens;
  Future<void>? _refreshing;

  /// Called when the server no longer accepts the session, so the app can return to the login screen.
  void Function(String message)? onSessionExpired;

  void startSession(SessionTokens tokens) => _tokens = tokens;

  void endSession() => _tokens = null;

  /// Query parameters that are null are left out.
  Future<Json> get(String path, {Map<String, Object?> query = const {}}) => _request('GET', path, query: query);

  Future<Json> post(String path, [Json? body]) => _request('POST', path, body: body);

  Future<Json> put(String path, [Json? body]) => _request('PUT', path, body: body);

  Future<void> delete(String path) => _request('DELETE', path);

  /// Sends one file as `multipart/form-data`.
  Future<Json> upload(String path, {required List<int> bytes, required String contentType}) async {
    final response = await _sendWithSession(
      () => http.MultipartRequest('POST', _uri(path))
        ..files.add(
          http.MultipartFile.fromBytes('file', bytes, filename: 'image', contentType: MediaType.parse(contentType)),
        ),
    );
    return _readBody(response);
  }

  /// Reads a file. The answer is returned as it is, because the image cache also needs its status and headers.
  Future<http.Response> getFile(String path, {Map<String, String> headers = const {}}) =>
      _sendWithSession(() => http.Request('GET', _uri(path))..headers.addAll(headers));

  Future<Json> _request(String method, String path, {Json? body, Map<String, Object?> query = const {}}) async {
    final uri = _uri(path, query);
    final response = await _sendWithSession(() => _jsonRequest(method, uri, body));
    return _readBody(response);
  }

  /// Takes a function and not a request, because a request can be sent only once and a retry needs a new one.
  Future<http.Response> _sendWithSession(http.BaseRequest Function() createRequest) async {
    final usedTokens = _tokens;
    final response = await _send(createRequest(), usedTokens);
    if (response.statusCode != HttpStatus.unauthorized || usedTokens == null) {
      return response;
    }

    // Another request may have renewed the tokens while this one was waiting for its answer.
    if (identical(_tokens, usedTokens)) {
      // The refresh token changes with every use, so all requests that fail together wait for one refresh.
      await (_refreshing ??= _refresh(usedTokens).whenComplete(() {
        _refreshing = null;
      }));
    }

    return _send(createRequest(), _tokens);
  }

  Future<void> _refresh(SessionTokens expired) async {
    final request = _jsonRequest('POST', _uri('/api/auth/refresh'), {'refreshToken': expired.refreshToken});
    final response = await _send(request, expired);

    if (response.statusCode == HttpStatus.unauthorized) {
      // After a logout in the meantime there is no session left to report.
      if (identical(_tokens, expired)) {
        endSession();
        onSessionExpired?.call(_sessionExpiredMessage);
      }
      throw const ApiException(_sessionExpiredMessage);
    }

    final renewed = SessionTokens.fromJson(_readBody(response));
    if (identical(_tokens, expired)) {
      _tokens = renewed;
    }
  }

  Future<http.Response> _send(http.BaseRequest request, SessionTokens? tokens) async {
    if (tokens != null) {
      request.headers[HttpHeaders.authorizationHeader] = 'Bearer ${tokens.accessToken}';
    }

    try {
      return await _http.send(request).then(http.Response.fromStream).timeout(_timeout);
    } on TimeoutException {
      throw const ApiException('The server did not answer in time. Try again.');
    } on http.ClientException {
      throw ApiException('The server at $_baseUri cannot be reached. Check that it is running and try again.');
    }
  }

  Uri _uri(String path, [Map<String, Object?> query = const {}]) {
    final parameters = {
      for (final MapEntry(:key, :value) in query.entries)
        if (value != null) key: value.toString(),
    };
    return _baseUri.replace(path: path, queryParameters: parameters.isEmpty ? null : parameters);
  }

  static http.Request _jsonRequest(String method, Uri uri, Json? body) {
    final request = http.Request(method, uri);
    if (body != null) {
      request.headers[HttpHeaders.contentTypeHeader] = 'application/json';
      request.body = jsonEncode(body);
    }
    return request;
  }

  /// Returns the JSON object of a successful answer (empty for 204) and throws the server's message otherwise.
  static Json _readBody(http.Response response) {
    final body = _tryDecode(response.bodyBytes);
    if (response.statusCode >= 200 && response.statusCode < 300) {
      return body ?? const {};
    }

    final message = body?['message'] as String?;
    if (message == null) {
      throw ApiException('The server could not process the request (status ${response.statusCode}). Try again.');
    }

    final errors = body?['errors'] as Json? ?? const {};
    throw ApiException(
      message,
      isNotFound: response.statusCode == HttpStatus.notFound,
      fieldErrors: {for (final MapEntry(:key, :value) in errors.entries) key: (value as List<dynamic>).join('\n')},
    );
  }

  static Json? _tryDecode(List<int> bytes) {
    try {
      return jsonDecode(utf8.decode(bytes)) as Json?;
    } on FormatException {
      // An empty answer, or one that does not come from the API.
      return null;
    }
  }
}
