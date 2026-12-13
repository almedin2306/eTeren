import 'dart:io';

import 'package:file_picker/file_picker.dart';
import 'package:flutter/foundation.dart';

import '../core/api_exception.dart';
import '../models/species.dart';
import '../services/species_service.dart';

/// An image in the species form: already on the server ([id] is set), or picked from the disk and not yet sent.
class EditedImage {
  EditedImage.saved(int this.id) : bytes = null, _contentType = null;

  EditedImage.picked(Uint8List this.bytes, String this._contentType);

  int? id;
  final Uint8List? bytes;
  final String? _contentType;
}

/// Images of the species form. Nothing is sent until [save], so Cancel leaves the species as it was.
class SpeciesImagesEditor extends ChangeNotifier {
  static const maxImages = 10;
  static const _maxBytes = 10 * 1024 * 1024;
  static const _firstBytes = {
    'image/jpeg': [0xFF, 0xD8, 0xFF],
    'image/png': [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A],
  };

  final List<EditedImage> _images = [];
  final List<int> _deletedIds = [];
  EditedImage? _primary;
  String? _error;
  bool _changed = false;
  bool _disposed = false;

  List<EditedImage> get images => List.unmodifiable(_images);
  EditedImage? get primary => _primary;
  String? get error => _error;
  bool get changed => _changed;
  bool get isFull => _images.length >= maxImages;

  void load(List<SpeciesImage> saved) {
    for (final image in saved) {
      final edited = EditedImage.saved(image.id);
      _images.add(edited);
      if (image.isMain) {
        _primary = edited;
      }
    }
    notifyListeners();
  }

  Future<void> add(List<PlatformFile> files) async {
    _error = null;
    for (final file in files) {
      if (isFull) {
        _error = 'A species can have at most $maxImages images.';
        break;
      }

      try {
        final image = await _read(file);
        if (image == null) {
          _error = '"${file.name}" was not added. Choose a JPG or PNG image of at most 10 MB.';
          continue;
        }
        _images.add(image);
        _primary ??= image;
        _changed = true;
      } on FileSystemException {
        _error = '"${file.name}" could not be read. Close it in other programs and try again.';
      }
    }
    if (!_disposed) {
      notifyListeners();
    }
  }

  void makePrimary(EditedImage image) {
    _primary = image;
    _changed = true;
    notifyListeners();
  }

  void remove(EditedImage image) {
    _images.remove(image);
    if (image.id case final id?) {
      _deletedIds.add(id);
    }
    if (_primary == image) {
      _primary = _images.firstOrNull;
    }
    _error = null;
    _changed = true;
    notifyListeners();
  }

  /// Sends the changes one by one. After a failure the rest can be sent by saving again.
  Future<void> save(SpeciesService service, int speciesId) async {
    if (!_changed) {
      return;
    }

    // Deletes go first, so a full species has room for the new images.
    while (_deletedIds.isNotEmpty) {
      await _delete(service, speciesId, _deletedIds.first);
      _deletedIds.removeAt(0);
    }
    for (final image in _images.where((image) => image.id == null).toList()) {
      final saved = await service.addImage(speciesId, bytes: image.bytes!, contentType: image._contentType!);
      image.id = saved.id;
    }
    if (_primary case final primary?) {
      await service.setMainImage(speciesId, primary.id!);
    }
    _changed = false;
  }

  static Future<void> _delete(SpeciesService service, int speciesId, int imageId) async {
    try {
      await service.deleteImage(speciesId, imageId);
    } on ApiException catch (exception) {
      // Already deleted, by another user or by an earlier attempt whose answer was lost: the goal is reached.
      if (!exception.isNotFound) {
        rethrow;
      }
    }
  }

  /// The session can end while the picked files are still being read.
  @override
  void dispose() {
    _disposed = true;
    super.dispose();
  }

  /// Returns null for a file that is too large or is not a JPG or PNG image, whatever its name says.
  static Future<EditedImage?> _read(PlatformFile file) async {
    final length = await file.length();
    if (length == null) {
      throw FileSystemException('The size of the file is not known.', file.name);
    }
    if (length == 0 || length > _maxBytes) {
      return null;
    }

    final bytes = await file.readAsBytes();
    for (final MapEntry(key: contentType, value: start) in _firstBytes.entries) {
      if (bytes.length >= start.length && listEquals(bytes.sublist(0, start.length), start)) {
        return EditedImage.picked(bytes, contentType);
      }
    }
    return null;
  }
}
