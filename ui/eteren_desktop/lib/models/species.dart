import '../core/api_client.dart';

String speciesImagePath(int speciesId, int imageId) => '/api/species/$speciesId/images/$imageId';

/// One row of the catalogue.
class SpeciesRow {
  SpeciesRow.fromJson(Json json)
    : id = json['id'] as int,
      scientificName = json['scientificName'] as String,
      commonName = json['commonName'] as String?,
      familyName = json['familyName'] as String,
      isSensitive = json['isSensitive'] as bool,
      observationCount = json['observationCount'] as int,
      mainImageId = json['mainImageId'] as int?;

  final int id;
  final String scientificName;
  final String? commonName;
  final String familyName;
  final bool isSensitive;
  final int observationCount;
  final int? mainImageId;

  String? get imagePath => mainImageId == null ? null : speciesImagePath(id, mainImageId!);
}

class SpeciesImage {
  SpeciesImage.fromJson(Json json) : id = json['id'] as int, isMain = json['isMain'] as bool;

  final int id;
  final bool isMain;
}

/// A species opened for editing.
class Species {
  Species.fromJson(Json json)
    : id = json['id'] as int,
      scientificName = json['scientificName'] as String,
      commonName = json['commonName'] as String?,
      genusId = json['genusId'] as int,
      description = json['description'] as String?,
      isSensitive = json['isSensitive'] as bool,
      images = [for (final image in json['images'] as List<dynamic>) SpeciesImage.fromJson(image as Json)];

  final int id;
  final String scientificName;
  final String? commonName;
  final int genusId;
  final String? description;
  final bool isSensitive;
  final List<SpeciesImage> images;
}
