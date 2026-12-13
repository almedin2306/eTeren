/// The reference tables of the API. They differ only in their names, their parent table and, for cities, a location,
/// so one screen and one form serve all of them.
enum ReferenceTable {
  countries('Countries', 'country', 'countries'),
  cities('Cities', 'city', 'cities', parent: countries, parentKey: 'country', hasLocation: true),
  categories('Categories', 'category', 'categories'),
  subcategories('Subcategories', 'subcategory', 'subcategories', parent: categories, parentKey: 'category'),
  families('Families', 'family', 'families', parent: subcategories, parentKey: 'subcategory'),
  genera('Genera', 'genus', 'genera', parent: families, parentKey: 'family'),
  habitats('Habitats', 'habitat', 'habitats'),
  sexes('Sexes', 'sex', 'sexes'),
  lifeStages('Life stages', 'life stage', 'life-stages'),
  observationMethods('Observation methods', 'observation method', 'observation-methods'),
  occupations('Occupations', 'occupation', 'occupations'),
  tripDifficulties('Trip difficulties', 'trip difficulty', 'trip-difficulties');

  const ReferenceTable(
    this.title,
    this.singular,
    this._route, {
    this.parent,
    this.parentKey = '',
    this.hasLocation = false,
  });

  final String title;

  /// For texts such as "Add city".
  final String singular;

  final String _route;

  final ReferenceTable? parent;

  /// The API names the parent fields after it: country -> countryId and countryName.
  final String parentKey;

  final bool hasLocation;

  String get path => '/api/$_route';

  String get parentIdField => '${parentKey}Id';

  String get parentNameField => '${parentKey}Name';

  /// "city" -> "City", for the start of a sentence.
  String get singularCapitalized => singular[0].toUpperCase() + singular.substring(1);
}
