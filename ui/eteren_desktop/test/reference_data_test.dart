import 'dart:async';
import 'dart:convert';

import 'package:eteren_desktop/core/api_client.dart';
import 'package:eteren_desktop/core/app_theme.dart';
import 'package:eteren_desktop/screens/reference_data_screen.dart';
import 'package:eteren_desktop/services/reference_service.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

/// Answers like the API for countries and categories with subcategories.
class _FakeApi {
  final rows = <String, List<Map<String, Object?>>>{
    'countries': [
      for (var i = 1; i <= 12; i++) {'id': i, 'name': 'Country $i'},
    ],
    'categories': [],
    'subcategories': [],
  };
  String? deleteBlockedReason;

  /// While it is set, answers to writes wait for it.
  Completer<void>? hold;

  /// A table that cannot be read.
  String? brokenTable;
  final requests = <String>[];

  Future<http.Response> handle(http.Request request) async {
    requests.add('${request.method} ${request.url.path}');
    final segments = request.url.pathSegments;
    if (segments[1] == brokenTable) {
      return _json({'message': 'The database is not available.'}, 500);
    }
    if (request.method != 'GET') {
      await hold?.future;
    }
    final table = rows[segments[1]]!;
    final id = segments.length > 2 ? int.parse(segments[2]) : null;

    switch (request.method) {
      case 'GET' when id == null:
        return _page(table, request.url.queryParameters);
      case 'GET':
        return _json({'item': table.singleWhere((row) => row['id'] == id), 'deleteBlockedReason': deleteBlockedReason});
      case 'DELETE':
        table.removeWhere((row) => row['id'] == id);
        return http.Response('', 204);
      default:
        final body = jsonDecode(request.body) as Map<String, dynamic>;
        if (table.any((row) => row['name'] == body['name'] && row['id'] != id)) {
          return _json({
            'message': 'Some fields are not valid.',
            'errors': {
              'name': ['Another country already has this name.'],
            },
          }, 400);
        }
        final row = {'id': id ?? table.length + 1, ...body};
        table
          ..removeWhere((existing) => existing['id'] == id)
          ..add(row);
        return _json(row, id == null ? 201 : 200);
    }
  }

  http.Response _page(List<Map<String, Object?>> table, Map<String, String> query) {
    final search = query['search'] ?? '';
    final found = table.where((row) => (row['name']! as String).contains(search)).toList()
      ..sort((a, b) => (b['id']! as int).compareTo(a['id']! as int));
    final size = int.parse(query['pageSize']!);
    final skip = (int.parse(query['page']!) - 1) * size;
    return _json({'items': found.skip(skip).take(size).toList(), 'totalCount': found.length});
  }

  static http.Response _json(Object body, [int status = 200]) => http.Response(jsonEncode(body), status);
}

Future<_FakeApi> _open(WidgetTester tester) async {
  tester.view.physicalSize = const Size(1280, 900);
  tester.view.devicePixelRatio = 1;
  addTearDown(tester.view.reset);

  final fake = _FakeApi();
  final api = ApiClient(MockClient(fake.handle), baseUrl: 'http://api.test');
  await tester.pumpWidget(
    Provider(
      create: (_) => ReferenceService(api),
      child: MaterialApp(
        theme: AppTheme.light,
        home: const Scaffold(body: ReferenceDataScreen()),
      ),
    ),
  );
  await tester.pumpAndSettle();
  return fake;
}

Future<void> _tap(WidgetTester tester, Finder finder) async {
  await tester.tap(finder);
  await tester.pumpAndSettle();
}

Finder _button(String text) => find.ancestor(of: find.text(text), matching: find.bySubtype<ButtonStyleButton>());

bool _enabled(WidgetTester tester, String text) => tester.widget<ButtonStyleButton>(_button(text)).enabled;

void main() {
  testWidgets('paging and search', (tester) async {
    await _open(tester);
    expect(find.text('1–10 of 12'), findsOneWidget);
    expect(find.text('Country 12'), findsOneWidget);
    expect(find.text('Country 1'), findsNothing);

    await _tap(tester, find.byTooltip('Next page'));
    expect(find.text('11–12 of 12'), findsOneWidget);
    expect(find.text('Country 1'), findsOneWidget);

    await tester.enterText(find.byType(TextField), 'Country 11');
    await tester.pumpAndSettle(const Duration(milliseconds: 400));
    expect(find.text('1–1 of 1'), findsOneWidget);
  });

  testWidgets('a new row is at the top, also after a search', (tester) async {
    await _open(tester);
    await tester.enterText(find.byType(TextField), 'nothing');
    await tester.pumpAndSettle(const Duration(milliseconds: 400));
    expect(find.text('No countries found.'), findsOneWidget);

    await _tap(tester, _button('Add country'));
    await _tap(tester, _button('Save'));
    expect(find.text('Enter a name of 1 to 100 characters.'), findsOneWidget);

    await tester.enterText(find.widgetWithText(TextFormField, 'Name *'), 'Country 3');
    await _tap(tester, _button('Save'));
    expect(find.text('Another country already has this name.'), findsOneWidget);

    await tester.enterText(find.widgetWithText(TextFormField, 'Name *'), 'Austria');
    await _tap(tester, _button('Save'));
    expect(find.text('Country "Austria" has been added.'), findsOneWidget);
    expect(find.text('1–10 of 13'), findsOneWidget);
    expect(tester.getTopLeft(find.text('Austria')).dy, lessThan(tester.getTopLeft(find.text('Country 12')).dy));
  });

  testWidgets('delete asks first and is disabled with a reason when the row is in use', (tester) async {
    final api = await _open(tester);

    await _tap(tester, find.text('Country 12'));
    await _tap(tester, _button('Delete'));
    await _tap(tester, _button('Cancel').last);
    expect(api.requests, isNot(contains('DELETE /api/countries/12')));

    await _tap(tester, _button('Delete'));
    await _tap(tester, _button('Delete').last);
    expect(find.text('Country "Country 12" has been deleted.'), findsOneWidget);
    expect(find.text('1–10 of 11'), findsOneWidget);

    api.deleteBlockedReason = "Used by 2 cities, so it can't be deleted.";
    await _tap(tester, find.text('Country 11'));
    expect(find.text("Used by 2 cities, so it can't be deleted."), findsOneWidget);
    expect(_enabled(tester, 'Delete'), isFalse);
  });

  testWidgets('a row that needs a parent cannot be added while there are no parents', (tester) async {
    final api = await _open(tester);

    await _tap(tester, find.text('Subcategories'));
    expect(_enabled(tester, 'Add subcategory'), isFalse);
    expect(find.byTooltip('Add a category first: every subcategory belongs to one.'), findsOneWidget);

    api.rows['categories']!.add({'id': 1, 'name': 'Animals'});
    await _tap(tester, find.text('Categories'));
    await _tap(tester, find.text('Subcategories'));
    await _tap(tester, _button('Add subcategory'));
    await tester.enterText(find.widgetWithText(TextFormField, 'Name *'), 'Birds');
    await _tap(tester, _button('Save'));
    expect(find.text('Select a category from the list.'), findsOneWidget);

    await _tap(tester, find.text('Category *'));
    await _tap(tester, find.text('Animals').last);
    await _tap(tester, _button('Save'));
    expect(api.rows['subcategories']!.single, {'id': 1, 'name': 'Birds', 'categoryId': 1});
  });

  testWidgets('the form cannot be closed while it is being saved', (tester) async {
    final api = await _open(tester);
    await _tap(tester, _button('Add country'));
    await tester.enterText(find.widgetWithText(TextFormField, 'Name *'), 'Austria');
    api.hold = Completer();
    await tester.tap(_button('Save'));
    await tester.pump();

    expect(_enabled(tester, 'Cancel'), isFalse);
    expect(tester.widget<IconButton>(find.widgetWithIcon(IconButton, LucideIcons.x)).onPressed, isNull);

    api.hold!.complete();
    await tester.pumpAndSettle();
    expect(find.byType(ReferenceDataScreen), findsOneWidget);
    expect(find.text('Austria'), findsOneWidget);
  });

  testWidgets('parents that could not be loaded can be loaded again', (tester) async {
    final api = await _open(tester);
    api.rows['categories']!.add({'id': 1, 'name': 'Animals'});
    api.brokenTable = 'categories';
    await _tap(tester, find.text('Subcategories'));
    expect(find.text('The database is not available.'), findsOneWidget);

    api.brokenTable = null;
    await _tap(tester, find.text('Try again'));
    expect(find.text('The database is not available.'), findsNothing);
    expect(_enabled(tester, 'Add subcategory'), isTrue);
  });

  testWidgets('after a refused save the user can go on typing in the same field', (tester) async {
    final api = await _open(tester);
    await _tap(tester, _button('Add country'));
    final name = find.widgetWithText(TextFormField, 'Name *');
    await tester.enterText(name, 'Country 3');
    api.hold = Completer();
    await tester.testTextInput.receiveAction(TextInputAction.done);
    await tester.pumpAndSettle();
    expect(tester.testTextInput.hasAnyClients, isFalse, reason: 'the form is locked');
    api.hold!.complete();
    await tester.pumpAndSettle();

    expect(find.text('Another country already has this name.'), findsOneWidget);
    expect(
      tester.widget<EditableText>(find.descendant(of: name, matching: find.byType(EditableText))).focusNode.hasFocus,
      isTrue,
    );
  });

  testWidgets('the search takes no more characters than the API allows', (tester) async {
    await _open(tester);
    await tester.enterText(find.byType(TextField), 'a' * 150);
    await tester.pumpAndSettle(const Duration(milliseconds: 400));
    expect(tester.widget<TextField>(find.byType(TextField)).controller!.text, hasLength(100));
  });
}
