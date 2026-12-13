import 'dart:convert';

import 'package:eteren_desktop/core/api_client.dart';
import 'package:eteren_desktop/core/api_exception.dart';
import 'package:eteren_desktop/providers/auth_provider.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';

http.Response _json(Object body, [int status = 200]) =>
    http.Response(jsonEncode(body), status, headers: {'content-type': 'application/json; charset=utf-8'});

ApiClient _client(MockClientHandler handler) =>
    ApiClient(MockClient(handler), baseUrl: 'http://api.test')
      ..startSession(const SessionTokens(accessToken: 'old', refreshToken: 'r1'));

Matcher _apiException(String message) =>
    throwsA(isA<ApiException>().having((exception) => exception.message, 'message', message));

void main() {
  test('requests that fail together wait for one refresh and are sent again', () async {
    var refreshes = 0;
    final api = _client((request) async {
      if (request.url.path == '/api/auth/refresh') {
        refreshes++;
        expect(request.headers['authorization'], 'Bearer old');
        expect(jsonDecode(request.body), {'refreshToken': 'r1'});
        return _json({'accessToken': 'new', 'refreshToken': 'r2'});
      }
      return request.headers['authorization'] == 'Bearer new'
          ? _json({'path': request.url.path})
          : _json({'message': 'Expired'}, 401);
    });

    final answers = await Future.wait([
      api.get('/a'),
      api.get('/b'),
      api.post('/c', {'name': 'x'}),
    ]);

    expect(refreshes, 1);
    expect(answers.map((answer) => answer['path']), ['/a', '/b', '/c']);
  });

  test('a refused refresh ends the session once', () async {
    final messages = <String>[];
    final api = _client((_) async => _json({'message': 'Expired'}, 401))..onSessionExpired = messages.add;

    await expectLater(
      Future.wait([api.get('/a'), api.get('/b')]),
      _apiException('Your session has expired. Log in again.'),
    );

    expect(messages, ['Your session has expired. Log in again.']);
  });

  test('a server that fails during the refresh does not end the session', () async {
    final messages = <String>[];
    final api = _client(
      (request) async => request.url.path == '/api/auth/refresh'
          ? _json({'message': 'Try later'}, 500)
          : _json({'message': 'Expired'}, 401),
    )..onSessionExpired = messages.add;

    await expectLater(api.get('/a'), _apiException('Try later'));
    expect(messages, isEmpty);
  });

  test('validation messages of the server are passed to the form', () async {
    final api = _client(
      (_) async => _json({
        'message': 'Some fields are not valid.',
        'errors': {
          'name': ['Enter a name.'],
        },
      }, 400),
    );

    await expectLater(
      api.post('/api/habitats', {'name': ''}),
      throwsA(isA<ApiException>().having((e) => e.fieldErrors, 'fieldErrors', {'name': 'Enter a name.'})),
    );
  });

  test('query parameters without a value are left out and a 204 has an empty body', () async {
    final api = _client((request) async {
      expect(request.url.toString(), 'http://api.test/api/species?search=saga+pedo&page=2');
      return http.Response('', 204);
    });

    expect(await api.get('/api/species', query: {'search': 'saga pedo', 'familyId': null, 'page': 2}), isEmpty);
  });

  test('a mobile user is refused and the opened session is closed on the server', () async {
    final paths = <String>[];
    final api = ApiClient(
      MockClient((request) async {
        paths.add(request.url.path);
        return request.url.path == '/api/auth/logout'
            ? http.Response('', 204)
            : _json({
                'accessToken': 'a',
                'refreshToken': 'r',
                'user': {
                  'firstName': 'Emina',
                  'lastName': 'Kovač',
                  'roles': ['User'],
                },
              });
      }),
      baseUrl: 'http://api.test',
    );
    final auth = AuthProvider(api);

    await expectLater(auth.login('mobile', 'test'), throwsA(isA<ApiException>()));

    expect(auth.user, isNull);
    expect(paths, ['/api/auth/login', '/api/auth/logout']);
  });
}
