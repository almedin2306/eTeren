import '../core/api_client.dart';
import '../models/details.dart';
import '../models/paged_result.dart';
import '../models/reference_table.dart';
import '../models/species.dart';
import '../models/taxonomy.dart';
import 'reference_service.dart';

/// Names are the values of `sortBy` in the API.
enum SpeciesSort {
  newest('Newest'),
  scientificName('ScientificName'),
  mostObserved('MostObserved');

  const SpeciesSort(this.apiValue);

  final String apiValue;
}

class SpeciesService {
  const SpeciesService(this._api, this._references);

  static const _path = '/api/species';

  final ApiClient _api;
  final ReferenceService _references;

  Future<PagedResult<SpeciesRow>> getPage({
    required int page,
    required int pageSize,
    required SpeciesSort sort,
    String? search,
    int? categoryId,
    int? subcategoryId,
    int? familyId,
  }) async {
    final json = await _api.get(
      _path,
      query: {
        'page': page,
        'pageSize': pageSize,
        'sortBy': sort.apiValue,
        'search': search,
        'categoryId': categoryId,
        'subcategoryId': subcategoryId,
        'familyId': familyId,
      },
    );
    return PagedResult.fromJson(json, SpeciesRow.fromJson);
  }

  Future<Details<Species>> getDetails(int id) async => Details.fromJson(await _api.get('$_path/$id'), Species.fromJson);

  Future<Taxonomy> getTaxonomy() async {
    final [categories, subcategories, families, genera] = await Future.wait([
      _references.getOptions(ReferenceTable.categories),
      _references.getOptions(ReferenceTable.subcategories),
      _references.getOptions(ReferenceTable.families),
      _references.getOptions(ReferenceTable.genera),
    ]);
    return Taxonomy(categories: categories, subcategories: subcategories, families: families, genera: genera);
  }

  /// Creates a species, or changes the one with the given [id].
  Future<Species> save({
    required int? id,
    required String scientificName,
    required String commonName,
    required int genusId,
    required String description,
    required bool isSensitive,
  }) async {
    final body = {
      'scientificName': scientificName,
      'commonName': commonName,
      'genusId': genusId,
      'description': description,
      'isSensitive': isSensitive,
    };
    return Species.fromJson(id == null ? await _api.post(_path, body) : await _api.put('$_path/$id', body));
  }

  Future<void> delete(int id) => _api.delete('$_path/$id');

  Future<SpeciesImage> addImage(int speciesId, {required List<int> bytes, required String contentType}) async =>
      SpeciesImage.fromJson(await _api.upload('$_path/$speciesId/images', bytes: bytes, contentType: contentType));

  Future<void> setMainImage(int speciesId, int imageId) => _api.put('${speciesImagePath(speciesId, imageId)}/main');

  Future<void> deleteImage(int speciesId, int imageId) => _api.delete(speciesImagePath(speciesId, imageId));
}
