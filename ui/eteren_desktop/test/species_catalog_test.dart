import 'dart:async';
import 'dart:convert';
import 'dart:io';
import 'dart:typed_data';

import 'package:cross_file/cross_file.dart';
import 'package:eteren_desktop/core/api_client.dart';
import 'package:eteren_desktop/core/app_theme.dart';
import 'package:eteren_desktop/providers/unsaved_changes.dart';
import 'package:eteren_desktop/screens/species_catalog_screen.dart';
import 'package:eteren_desktop/services/image_cache.dart';
import 'package:eteren_desktop/services/reference_service.dart';
import 'package:eteren_desktop/services/species_service.dart';
import 'package:eteren_desktop/widgets/reference_dropdown.dart';
import 'package:file_picker_platform_interface/file_picker_platform_interface.dart';
import 'package:flutter_cache_manager/flutter_cache_manager.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

/// The smallest valid PNG: one pixel.
final _png = base64Decode(
  'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==',
);

final class _File extends PlatformFile {
  _File(this.name, this._bytes, {this.reading, this.locked = false});

  final Uint8List _bytes;

  /// The content is available only when this is completed.
  final Completer<void>? reading;

  /// Another program keeps the file open.
  final bool locked;

  @override
  final String name;

  @override
  Uri get uri => Uri.parse('memory:$name');

  @override
  XFile get xFile => XFile.fromData(_bytes, name: name);

  @override
  int? lengthSync() => _bytes.length;

  @override
  Future<int?> length() async => _bytes.length;

  @override
  Future<Uint8List> readAsBytes() async {
    await reading?.future;
    return locked ? throw const FileSystemException('The file is in use.') : _bytes;
  }

  @override
  Stream<Uint8List> readAsByteStream() => Stream.value(_bytes);
}

/// Returns [files] instead of opening the Windows dialog.
class _Picker extends FilePickerPlatform {
  List<PlatformFile> files = const [];

  @override
  Future<List<PlatformFile>> pickFiles({
    String? dialogTitle,
    String? initialDirectory,
    FileType type = FileType.any,
    List<String>? allowedExtensions,
    Function(FilePickerStatus)? onFileLoading,
    int compressionQuality = 0,
    AndroidOptions androidOptions = const AndroidOptions(),
    DarwinOptions darwinOptions = const DarwinOptions(),
    WindowsOptions windowsOptions = const WindowsOptions(),
    LinuxOptions linuxOptions = const LinuxOptions(),
    WebOptions webOptions = const WebOptions(),
  }) async => files;
}

/// Images are not read in these tests: the real cache needs the folders of Windows.
class _NoImages extends ApiImageCache {
  _NoImages(super.api);

  @override
  Stream<FileResponse> getFileStream(
    String url, {
    String? key,
    Map<String, String>? headers,
    bool withProgress = false,
  }) => const Stream.empty();
}

class _FakeApi {
  final species = <Map<String, Object?>>[
    {'id': 1, 'scientificName': 'Saga pedo', 'genusId': 1},
    {'id': 2, 'scientificName': 'Orchis militaris', 'genusId': 2},
  ];
  final genera = <Map<String, Object?>>[
    {'id': 1, 'name': 'Saga', 'familyId': 1, 'familyName': 'Tettigoniidae'},
    {'id': 2, 'name': 'Orchis', 'familyId': 2, 'familyName': 'Orchidaceae'},
  ];
  final writes = <String>[];
  Map<String, String> lastQuery = const {};
  bool refuseTaxonomy = false;
  bool refuseImages = false;

  /// While it is set, answers to writes wait for it.
  Completer<void>? hold;

  /// Image of species 1 that another user has already deleted.
  bool hasDeletedImage = false;
  int _lastImageId = 0;

  Future<http.Response> handle(http.Request request) async {
    final path = request.url.path;
    if (request.method != 'GET') {
      writes.add('${request.method} $path');
      await hold?.future;
    }

    if (refuseTaxonomy && request.method == 'GET' && path == '/api/genera') {
      return _json({'message': 'The database is not available.'}, 500);
    }

    switch ((request.method, path)) {
      case ('GET', '/api/categories'):
        return _page([
          {'id': 1, 'name': 'Animals'},
          {'id': 2, 'name': 'Plants'},
        ]);
      case ('GET', '/api/subcategories'):
        return _page([
          {'id': 1, 'name': 'Orthoptera', 'categoryId': 1, 'categoryName': 'Animals'},
          {'id': 2, 'name': 'Orchids', 'categoryId': 2, 'categoryName': 'Plants'},
        ]);
      case ('GET', '/api/families'):
        return _page([
          {'id': 1, 'name': 'Tettigoniidae', 'subcategoryId': 1, 'subcategoryName': 'Orthoptera'},
          {'id': 2, 'name': 'Orchidaceae', 'subcategoryId': 2, 'subcategoryName': 'Orchids'},
        ]);
      case ('GET', '/api/genera'):
        return _page(genera);
      case ('POST', '/api/genera'):
        final genus = {'id': 3, 'familyName': 'Tettigoniidae', ..._body(request)};
        genera.add(genus);
        return _json(genus, 201);
      case ('GET', '/api/species'):
        lastQuery = request.url.queryParameters;
        return _page([for (final row in species.reversed) _row(row)]);
      case ('POST', '/api/species'):
        final row = {'id': species.length + 1, ..._body(request)};
        species.add(row);
        return _json(_details(row), 201);
      case ('POST', _):
        return refuseImages
            ? _json({'message': 'The disk is full.'}, 500)
            : _json({'id': ++_lastImageId, 'isMain': _lastImageId == 1}, 201);
      case ('DELETE', '/api/species/1/images/9'):
        return _json({'message': 'This image does not exist.'}, 404);
      case ('PUT', final path) when path.endsWith('/main'):
        return http.Response('', 204);
      case ('PUT', _):
        final row = species.singleWhere((row) => path.endsWith('/${row['id']}'))..addAll(_body(request));
        return _json(_details(row));
      default:
        final row = species.singleWhere((row) => path.endsWith('/${row['id']}'));
        return _json({'item': _details(row), 'deleteBlockedReason': "Used by 6 observations, so it can't be deleted."});
    }
  }

  static Map<String, dynamic> _body(http.Request request) => jsonDecode(request.body) as Map<String, dynamic>;

  static Map<String, Object?> _row(Map<String, Object?> row) => {
    'isSensitive': false,
    ...row,
    'familyName': 'Family',
    'observationCount': 0,
  };

  Map<String, Object?> _details(Map<String, Object?> row) => {
    'isSensitive': false,
    ...row,
    'images': [
      if (hasDeletedImage && row['id'] == 1) {'id': 9, 'isMain': false},
    ],
  };

  static http.Response _page(List<Object> items) => _json({'items': items, 'totalCount': items.length});

  static http.Response _json(Object body, [int status = 200]) => http.Response(jsonEncode(body), status);
}

void main() {
  late _FakeApi api;
  late _Picker picker;

  Future<void> open(WidgetTester tester) async {
    tester.view.physicalSize = const Size(1280, 1000);
    tester.view.devicePixelRatio = 1;
    addTearDown(tester.view.reset);

    api = _FakeApi();
    FilePickerPlatform.instance = picker = _Picker();
    final client = ApiClient(MockClient(api.handle), baseUrl: 'http://api.test');
    await tester.pumpWidget(
      MultiProvider(
        providers: [
          Provider(create: (_) => UnsavedChanges()),
          Provider<ApiImageCache>(create: (_) => _NoImages(client)),
          Provider(create: (_) => ReferenceService(client)),
          Provider(create: (context) => SpeciesService(client, context.read<ReferenceService>())),
        ],
        child: MaterialApp(
          theme: AppTheme.light,
          home: const Scaffold(body: SpeciesCatalogScreen()),
        ),
      ),
    );
    await tester.pumpAndSettle();
  }

  Future<void> tap(WidgetTester tester, Finder finder) async {
    await tester.ensureVisible(finder);
    await tester.tap(finder);
    await tester.pumpAndSettle();
  }

  Finder button(String text) => find.ancestor(of: find.text(text), matching: find.bySubtype<ButtonStyleButton>());

  testWidgets('filters narrow each other and sorting is sent to the server', (tester) async {
    await open(tester);

    await tap(tester, button('Category'));
    await tap(tester, find.text('Plants'));
    expect(api.lastQuery['categoryId'], '2');

    await tap(tester, button('Family'));
    expect(find.text('Tettigoniidae'), findsNothing);
    await tap(tester, find.text('Orchidaceae'));
    expect(api.lastQuery['familyId'], '2');

    await tap(tester, button('Plants'));
    await tap(tester, find.text('All categories'));
    expect(api.lastQuery.keys, isNot(contains('familyId')));

    await tap(tester, find.text('Species'));
    expect(api.lastQuery['sortBy'], 'ScientificName');
    await tap(tester, find.text('Species'));
    expect(api.lastQuery['sortBy'], 'Newest');
  });

  testWidgets('a species is added with a new genus and images', (tester) async {
    await open(tester);
    await tap(tester, button('Add species'));
    await tap(tester, button('Save'));
    expect(find.text('Enter a scientific name of 1 to 150 characters, for example Saga pedo.'), findsOneWidget);
    expect(find.text('Select a genus.'), findsOneWidget);

    await tester.enterText(find.widgetWithText(TextFormField, 'Scientific name *'), 'Decticus verrucivorus');
    await tap(tester, find.text('Family *'));
    await tap(tester, find.text('Tettigoniidae').last);
    expect(find.text('Animals'), findsOneWidget, reason: 'the family sets its category');

    await tap(tester, find.byTooltip('Add genus'));
    await tester.enterText(find.widgetWithText(TextFormField, 'Name *'), 'Decticus');
    await tap(tester, button('Save').last);
    expect(find.text('Decticus verrucivorus'), findsOneWidget, reason: 'the form keeps what was typed');

    picker.files = [_File('a.png', _png), _File('b.png', _png), _File('notes.jpg', utf8.encode('text'))];
    await tap(tester, button('Upload image'));
    expect(find.textContaining('"notes.jpg" was not added.'), findsOneWidget);
    expect(find.text('Primary'), findsOneWidget);
    expect(api.writes, ['POST /api/genera'], reason: 'images are sent only on Save');
    await tap(tester, find.byTooltip('Make primary'));

    await tap(tester, button('Save'));
    expect(api.species.last['genusId'], 3);
    expect(api.writes.skip(1), [
      'POST /api/species',
      'POST /api/species/3/images',
      'POST /api/species/3/images',
      'PUT /api/species/3/images/2/main',
    ]);
    expect(find.text('Species "Decticus verrucivorus" has been added.'), findsOneWidget);
    expect(find.text('Add species'), findsOneWidget, reason: 'the panel is closed');
  });

  testWidgets('when an image fails the species stays open and is not added twice', (tester) async {
    await open(tester);
    await tap(tester, find.text('Saga pedo'));
    expect(find.text("Used by 6 observations, so it can't be deleted."), findsOneWidget);

    picker.files = [_File('a.png', _png)];
    await tap(tester, button('Upload image'));
    api.refuseImages = true;
    await tap(tester, button('Save'));
    expect(find.textContaining('The species is saved, but not all of its images: The disk is full.'), findsOneWidget);

    api.refuseImages = false;
    await tap(tester, button('Save'));
    expect(find.text('Species "Saga pedo" has been saved.'), findsOneWidget);
    expect(api.species, hasLength(2));
  });

  testWidgets('another species is opened only after unsaved changes are discarded', (tester) async {
    await open(tester);
    await tap(tester, find.text('Saga pedo'));
    await tester.enterText(find.widgetWithText(TextFormField, 'Common name'), 'Changed');

    await tap(tester, find.text('Orchis militaris'));
    expect(find.text('Discard changes?'), findsOneWidget);
    await tap(tester, button('Cancel').last);
    expect(find.text('Changed'), findsOneWidget);

    await tap(tester, find.text('Orchis militaris'));
    await tap(tester, button('Discard'));
    expect(find.text('Changed'), findsNothing);
    expect(find.text('Orchidaceae'), findsOneWidget);
  });

  testWidgets('the panel cannot be left or changed while it is being saved', (tester) async {
    await open(tester);
    await tap(tester, find.text('Saga pedo'));
    await tap(tester, find.widgetWithText(TextFormField, 'Common name'));
    expect(tester.testTextInput.hasAnyClients, isTrue);
    api.hold = Completer();
    await tester.tap(button('Save'));
    await tester.pump();

    expect(tester.widget<ButtonStyleButton>(button('Cancel')).enabled, isFalse);
    await tester.tap(find.text('Orchis militaris'));
    await tester.pump();
    expect(find.text('Please wait until the current action is finished.'), findsOneWidget);
    expect(find.widgetWithText(TextFormField, 'Saga pedo'), findsOneWidget, reason: 'the panel still shows species A');
    picker.files = [_File('a.png', _png)];
    await tester.tap(button('Upload image'), warnIfMissed: false);
    await tester.tap(find.byType(Switch), warnIfMissed: false);
    await tester.pump();
    expect(find.text('Primary'), findsNothing);
    expect(tester.widget<Switch>(find.byType(Switch)).value, isFalse);
    expect(tester.testTextInput.hasAnyClients, isFalse, reason: 'the keyboard does not write into the form');

    api.hold!.complete();
    await tester.pumpAndSettle();
    expect(find.text('Edit species'), findsNothing);

    await tap(tester, find.text('Orchis militaris'));
    expect(find.text('Edit species'), findsOneWidget, reason: 'after the answer the list works again');
  });

  testWidgets('a species with a genus that was added later can be opened', (tester) async {
    await open(tester);
    api.genera.add({'id': 7, 'name': 'Isophya', 'familyId': 1, 'familyName': 'Tettigoniidae'});
    api.species.first['genusId'] = 7;

    await tap(tester, find.text('Saga pedo'));
    expect(find.text('Isophya'), findsOneWidget);
    expect(find.text('Animals'), findsOneWidget);
  });

  testWidgets('an image that somebody else deleted does not block saving', (tester) async {
    await open(tester);
    api.hasDeletedImage = true;
    await tester.tap(find.text('Saga pedo'));
    await tester.pump();
    await tester.pump(const Duration(seconds: 1));
    await tester.ensureVisible(find.byTooltip('Remove image'));
    await tester.tap(find.byTooltip('Remove image'));
    await tester.pumpAndSettle();

    await tap(tester, button('Save'));
    expect(api.writes, contains('DELETE /api/species/1/images/9'));
    expect(find.text('Species "Saga pedo" has been saved.'), findsOneWidget);
  });

  testWidgets('nothing can be saved while a picked image is still being read', (tester) async {
    await open(tester);
    await tap(tester, find.text('Saga pedo'));
    final reading = Completer<void>();
    picker.files = [_File('large.png', _png, reading: reading)];
    await tester.ensureVisible(button('Upload image'));
    await tester.tap(button('Upload image'));
    await tester.pump();
    expect(tester.widget<ButtonStyleButton>(button('Please wait...')).enabled, isFalse);

    reading.complete();
    await tester.pumpAndSettle();
    expect(find.text('Primary'), findsOneWidget);
    await tap(tester, button('Save'));
    expect(api.writes, contains('POST /api/species/1/images'));
  });

  testWidgets('a file that cannot be read does not stop the others', (tester) async {
    await open(tester);
    await tap(tester, button('Add species'));
    picker.files = [_File('a.png', _png), _File('open.png', _png, locked: true)];
    await tap(tester, button('Upload image'));
    expect(find.text('Primary'), findsOneWidget);
    expect(find.textContaining('"open.png" could not be read.'), findsOneWidget);
  });

  testWidgets('a new genus can be chosen although the taxonomy cannot be read again', (tester) async {
    await open(tester);
    await tap(tester, button('Add species'));
    await tap(tester, button('Save'));
    expect(find.text('Select a category.'), findsOneWidget);
    await tap(tester, find.text('Family *'));
    await tap(tester, find.text('Tettigoniidae').last);
    expect(find.text('Select a category.'), findsNothing, reason: 'the family sets its category');

    await tap(tester, find.byTooltip('Add genus'));
    await tester.enterText(find.widgetWithText(TextFormField, 'Name *'), 'Decticus');
    api.refuseTaxonomy = true;
    await tap(tester, button('Save').last);
    expect(find.text('Decticus'), findsOneWidget);
    expect(find.text('Select a genus.'), findsNothing);
  });

  testWidgets('a dropdown keeps the focus after a choice', (tester) async {
    await open(tester);
    await tap(tester, button('Add species'));
    await tap(tester, find.widgetWithText(TextFormField, 'Common name'));
    await tap(tester, find.text('Category *'));
    await tap(tester, find.text('Plants').last);

    final focused = FocusManager.instance.primaryFocus!.context!;
    expect(focused.findAncestorWidgetOfExactType<ReferenceDropdown>()?.label, 'Category *');
  });
}
