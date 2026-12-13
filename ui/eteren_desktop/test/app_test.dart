import 'dart:convert';

import 'package:eteren_desktop/core/api_client.dart';
import 'package:eteren_desktop/core/api_exception.dart';
import 'package:eteren_desktop/main.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:material_ui/material_ui.dart';

http.Response _json(Object body, [int status = 200]) =>
    http.Response(jsonEncode(body), status, headers: {'content-type': 'application/json; charset=utf-8'});

http.Response _session(String role) => _json({
  'accessToken': 'a',
  'refreshToken': 'r',
  'user': {
    'firstName': 'Amar',
    'lastName': 'Hodžić',
    'roles': [role],
  },
});

/// Answers a login with the given role, the list of families with [families] rows and every other list with none.
MockClientHandler _api(String role, {int families = 0}) => (request) async {
  if (request.method != 'GET') {
    return _session(role);
  }
  final items = [
    if (request.url.path == '/api/families')
      for (var id = 1; id <= families; id++) {'id': id, 'name': 'Family $id', 'subcategoryId': 1},
  ];
  return _json({'items': items, 'totalCount': items.length});
};

Future<ApiClient> _open(WidgetTester tester, MockClientHandler handler) async {
  tester.view.physicalSize = const Size(1280, 800);
  tester.view.devicePixelRatio = 1;
  addTearDown(tester.view.reset);

  final api = ApiClient(MockClient(handler), baseUrl: 'http://api.test');
  await tester.pumpWidget(createApp(api));
  return api;
}

Finder _field(String label) => find.widgetWithText(TextFormField, label);

Future<void> _login(WidgetTester tester) async {
  await tester.enterText(_field('Username *'), 'someone');
  await tester.enterText(_field('Password *'), 'test');
  await tester.tap(find.widgetWithText(FilledButton, 'Log in'));
  await tester.pumpAndSettle();
}

void main() {
  testWidgets('empty login fields show their messages and nothing is sent', (tester) async {
    await _open(tester, (_) async => fail('No request is expected.'));

    await tester.tap(find.widgetWithText(FilledButton, 'Log in'));
    await tester.pumpAndSettle();

    expect(find.text('Enter your username.'), findsOneWidget);
    expect(find.text('Enter your password.'), findsOneWidget);

    await tester.enterText(_field('Username *'), 'x');
    await tester.pumpAndSettle();
    expect(find.text('Enter your username.'), findsNothing);
  });

  testWidgets('an admin sees every section and can switch between them', (tester) async {
    await _open(tester, _api('Admin'));
    await _login(tester);

    expect(find.text('Field data / Species catalog'), findsOneWidget);
    await tester.tap(find.widgetWithText(ListTile, 'Reference data'));
    await tester.pumpAndSettle();
    expect(find.text('Administration / Reference data'), findsOneWidget);
  });

  testWidgets('a researcher does not see the administration', (tester) async {
    await _open(tester, _api('Researcher'));
    await _login(tester);

    expect(find.widgetWithText(ListTile, 'Species catalog'), findsOneWidget);
    expect(find.text('Reference data'), findsNothing);
    expect(find.text('Administration'), findsNothing);
  });

  testWidgets('the sidebar and the logout ask before unsaved changes are lost', (tester) async {
    await _open(tester, _api('Admin', families: 1));
    await _login(tester);
    await tester.tap(find.text('Add species'));
    await tester.pumpAndSettle();
    await tester.enterText(_field('Common name'), 'Changed');

    await tester.tap(find.widgetWithText(ListTile, 'Reference data'));
    await tester.pumpAndSettle();
    expect(find.text('Discard changes?'), findsOneWidget);
    await tester.tap(find.widgetWithText(TextButton, 'Cancel').last);
    await tester.pumpAndSettle();
    expect(find.text('Changed'), findsOneWidget);

    await tester.tap(find.byTooltip('Log out'));
    await tester.pumpAndSettle();
    await tester.tap(find.widgetWithText(FilledButton, 'Discard'));
    await tester.pumpAndSettle();
    expect(find.widgetWithText(FilledButton, 'Log in'), findsOneWidget);
  });

  testWidgets('an expired session closes open dialogs and explains the login screen', (tester) async {
    var expired = false;
    final api = await _open(
      tester,
      (request) async => expired ? _json({'message': 'Expired'}, 401) : _api('Admin')(request),
    );
    await _login(tester);
    showDialog<void>(
      context: tester.element(find.byType(ListTile).first),
      builder: (_) => const AlertDialog(content: Text('Open dialog')),
    );
    await tester.pumpAndSettle();
    expect(find.text('Open dialog'), findsOneWidget);

    expired = true;
    await expectLater(api.get('/api/species'), throwsA(isA<ApiException>()));
    await tester.pumpAndSettle();

    expect(find.text('Open dialog'), findsNothing);
    expect(find.text('Your session has expired. Log in again.'), findsOneWidget);
  });

  testWidgets('password reset: server messages, a new code after a minute, return to login', (tester) async {
    var codeRequests = 0;
    var resetAnswer = _json({
      'message': 'Some fields are not valid.',
      'errors': {
        'code': ['The code is incorrect or has expired.'],
      },
    }, 400);
    await _open(tester, (request) async {
      if (request.url.path == '/api/auth/forgot-password') {
        codeRequests++;
        return _json({'message': 'A code has been sent.'});
      }
      return resetAnswer;
    });

    await tester.tap(find.text('Forgot your password?'));
    await tester.pumpAndSettle();
    await tester.enterText(_field('E-mail *'), 'wrong');
    await tester.tap(find.text('Send code'));
    await tester.pumpAndSettle();
    expect(find.text('Enter an e-mail address in the format name@example.com.'), findsOneWidget);
    expect(codeRequests, 0);

    await tester.enterText(_field('E-mail *'), 'researcher@example.com');
    await tester.tap(find.text('Send code'));
    await tester.pump();
    await tester.pump();
    expect(find.text('A code has been sent.'), findsOneWidget);

    await tester.enterText(_field('Code *'), 'ABCD2345');
    await tester.enterText(_field('New password *'), 'short');
    await tester.enterText(_field('Confirm new password *'), 'other');
    await tester.tap(find.text('Change password'));
    await tester.pump();
    expect(find.text('Enter 8 to 50 characters with at least one letter and one digit.'), findsOneWidget);
    expect(find.text('The password and the confirmation do not match.'), findsOneWidget);

    await tester.enterText(_field('New password *'), 'lozinka123');
    await tester.enterText(_field('Confirm new password *'), 'lozinka123');
    await tester.tap(find.text('Change password'));
    await tester.pump();
    await tester.pump();
    expect(find.text('The code is incorrect or has expired.'), findsOneWidget);

    await tester.enterText(_field('Code *'), 'WXYZ6789');
    await tester.pump();
    expect(find.text('The code is incorrect or has expired.'), findsNothing);

    expect(find.textContaining('You can request a new code in'), findsOneWidget);
    for (var second = 0; second < 60; second++) {
      await tester.pump(const Duration(seconds: 1));
    }
    await tester.tap(find.text('Send a new code'));
    await tester.pump();
    await tester.pump();
    expect(codeRequests, 2);

    resetAnswer = _json({'message': 'Your password has been changed.'});
    await tester.tap(find.text('Change password'));
    await tester.pumpAndSettle();
    expect(find.text('Your password has been changed.'), findsOneWidget);
    expect(find.widgetWithText(FilledButton, 'Log in'), findsOneWidget);
  });

  testWidgets('a server error is shown although the fields are still empty', (tester) async {
    var available = true;
    await _open(
      tester,
      (_) async => available
          ? _json({'message': 'A code has been sent.'})
          : _json({'message': 'E-mails cannot be sent now.'}, 503),
    );
    await tester.tap(find.text('Forgot your password?'));
    await tester.pumpAndSettle();
    await tester.enterText(_field('E-mail *'), 'researcher@example.com');
    await tester.tap(find.text('Send code'));
    for (var second = 0; second <= 60; second++) {
      await tester.pump(const Duration(seconds: 1));
    }

    available = false;
    await tester.tap(find.text('Send a new code'));
    await tester.pumpAndSettle();
    expect(find.text('E-mails cannot be sent now.'), findsOneWidget);
    expect(find.text('Enter the 8-character code from the e-mail.'), findsNothing);
  });
}
