import 'reference_item.dart';

/// Category -> subcategory -> family -> genus. The four tables are small and read together, so a choice in one
/// dropdown narrows the next one without a new request.
class Taxonomy {
  const Taxonomy({required this.categories, required this.subcategories, required this.families, required this.genera});

  const Taxonomy.empty() : this(categories: const [], subcategories: const [], families: const [], genera: const []);

  final List<ReferenceItem> categories;
  final List<ReferenceItem> subcategories;
  final List<ReferenceItem> families;
  final List<ReferenceItem> genera;

  /// Without a category all subcategories are returned; the same holds for the other levels.
  List<ReferenceItem> subcategoriesOf(int? categoryId) => _childrenOf(subcategories, categoryId);

  List<ReferenceItem> familiesOf({int? categoryId, int? subcategoryId}) {
    if (subcategoryId != null || categoryId == null) {
      return _childrenOf(families, subcategoryId);
    }
    final ids = {for (final subcategory in subcategoriesOf(categoryId)) subcategory.id};
    return families.where((family) => ids.contains(family.parentId)).toList();
  }

  List<ReferenceItem> generaOf({int? categoryId, int? subcategoryId, int? familyId}) {
    if (familyId != null) {
      return _childrenOf(genera, familyId);
    }
    final ids = {for (final family in familiesOf(categoryId: categoryId, subcategoryId: subcategoryId)) family.id};
    return genera.where((genus) => ids.contains(genus.parentId)).toList();
  }

  /// This copy is read once, so a genus that somebody added later is missing until it is read again.
  bool hasGenus(int id) => genera.any((genus) => genus.id == id);

  bool hasFamily(int id) => families.any((family) => family.id == id);

  Taxonomy withGenus(ReferenceItem genus) => Taxonomy(
    categories: categories,
    subcategories: subcategories,
    families: families,
    genera: [...genera, genus]..sort((a, b) => a.name.toLowerCase().compareTo(b.name.toLowerCase())),
  );

  /// The parent of a row of this copy. The four tables are read together, so a row always has its parent here.
  int parentOf(List<ReferenceItem> level, int id) => level.singleWhere((item) => item.id == id).parentId!;

  static List<ReferenceItem> _childrenOf(List<ReferenceItem> level, int? parentId) =>
      parentId == null ? level : level.where((item) => item.parentId == parentId).toList();
}
