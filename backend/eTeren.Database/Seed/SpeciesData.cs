namespace eTeren.Database.Seed;

public sealed record SpeciesSeed(
    string Family,
    string ScientificName,
    string CommonName,
    string Description,
    bool IsSensitive = false,
    int ImageCount = 1)
{
    /// <summary>The first word of a scientific name is its genus.</summary>
    public string Genus => ScientificName.Split(' ')[0];

    /// <summary>Files in Seed/Images: "Saga pedo" -> saga-pedo-1.jpg, saga-pedo-2.jpg. The first one is the main image.</summary>
    public IEnumerable<string> ImageFiles =>
        Enumerable.Range(1, ImageCount).Select(number => $"{ScientificName.ToLowerInvariant().Replace(' ', '-')}-{number}.jpg");
}

/// <summary>Species of the catalogue on the first start. Every family and genus is in <see cref="ReferenceData"/>.</summary>
public static class SpeciesData
{
    public static readonly IReadOnlyList<SpeciesSeed> Species =
    [
        new("Acrididae", "Calliptamus italicus", "Italian locust",
            "Medium-sized grasshopper of dry, sunny grassland with sparse vegetation. The hind wings are pink at the base.",
            ImageCount: 2),
        new("Acrididae", "Oedipoda caerulescens", "Blue-winged grasshopper",
            "Well camouflaged on bare, stony ground. It shows its blue hind wings with a dark band only in flight.",
            ImageCount: 2),
        new("Acrididae", "Chorthippus brunneus", "Common field grasshopper",
            "Common in dry meadows, on road verges and on waste ground. The colour varies from grey and brown to green or pink."),
        new("Acrididae", "Pezotettix giornae", "Pezotettix grasshopper",
            "Small brown grasshopper with very short wings, found in warm grassland and scrub until late autumn."),
        new("Acrididae", "Anacridium aegyptium", "Egyptian locust",
            "One of the largest European grasshoppers, recognised by its vertically striped eyes. Adults spend the winter in trees and shrubs."),
        new("Tettigoniidae", "Saga pedo", "Predatory bush-cricket",
            "Large, wingless bush-cricket of dry grassland that hunts other insects. Only females are normally found, and populations are small and local.",
            IsSensitive: true, ImageCount: 2),
        new("Tettigoniidae", "Tettigonia viridissima", "Great green bush-cricket",
            "Large green bush-cricket with wings much longer than the body. Males sing from shrubs and tall plants on summer evenings."),
        new("Tettigoniidae", "Decticus verrucivorus", "Wart-biter",
            "Heavy bush-cricket of unimproved meadows and mountain pastures, usually green with dark spots.",
            ImageCount: 2),
        new("Gryllidae", "Gryllus campestris", "Field cricket",
            "Black cricket with a large round head that lives in burrows in warm, short grassland. Males sing at the entrance from April to July."),
        new("Gryllidae", "Oecanthus pellucens", "Italian tree cricket",
            "Slender, pale cricket that lives on herbs and shrubs. Its clear song is heard on warm nights in late summer."),

        new("Papilionidae", "Papilio machaon", "Swallowtail",
            "Large yellow and black butterfly with short tails on the hind wings. The caterpillars feed on plants of the carrot family.",
            ImageCount: 2),
        new("Papilionidae", "Iphiclides podalirius", "Scarce swallowtail",
            "Pale butterfly with dark stripes and long tails, common around blackthorn and orchards in warm areas."),
        new("Papilionidae", "Parnassius apollo", "Apollo",
            "Large white mountain butterfly with red eyespots. It depends on rocky slopes with stonecrops and is threatened by collecting and habitat loss.",
            IsSensitive: true, ImageCount: 2),
        new("Nymphalidae", "Aglais io", "Peacock butterfly",
            "Red-brown butterfly with a large eyespot on each wing. Adults spend the winter in hollow trees and buildings."),
        new("Pieridae", "Gonepteryx rhamni", "Common brimstone",
            "One of the first butterflies in spring. The closed wings look like a leaf; males are bright yellow, females pale green."),

        new("Lucanidae", "Lucanus cervus", "Stag beetle",
            "The largest beetle in Europe. Males have huge antler-like mandibles, and the larvae develop for years in rotting oak wood."),
        new("Coccinellidae", "Coccinella septempunctata", "Seven-spot ladybird",
            "Familiar red ladybird with seven black spots. Adults and larvae feed on aphids."),

        new("Accipitridae", "Aquila chrysaetos", "Golden eagle",
            "Large dark eagle of open mountain country that nests on cliffs. The few breeding pairs are sensitive to disturbance.",
            IsSensitive: true),
        new("Accipitridae", "Buteo buteo", "Common buzzard",
            "The most common bird of prey in farmland with scattered woods, often seen circling or sitting on posts."),
        new("Picidae", "Dendrocopos major", "Great spotted woodpecker",
            "Black and white woodpecker with red under the tail, found in all types of forest, parks and orchards.",
            ImageCount: 2),
        new("Corvidae", "Garrulus glandarius", "Eurasian jay",
            "Pinkish-brown crow with a bright blue wing patch. It hides acorns in autumn and so helps oaks to spread."),

        new("Lacertidae", "Podarcis muralis", "Common wall lizard",
            "Agile lizard of walls, rocks and railway embankments, very variable in colour and pattern."),
        new("Viperidae", "Vipera ammodytes", "Nose-horned viper",
            "Venomous snake of sunny karst and rocky slopes, recognised by the horn on its snout and the zigzag band on its back.",
            ImageCount: 2),
        new("Testudinidae", "Testudo hermanni", "Hermann's tortoise",
            "Land tortoise of Mediterranean scrub in Herzegovina. It is threatened by collecting, fires and traffic.",
            IsSensitive: true),

        new("Salamandridae", "Salamandra salamandra", "Fire salamander",
            "Black salamander with yellow spots that lives in damp deciduous forest and leaves its shelter on rainy days and at night.",
            ImageCount: 2),
        new("Bufonidae", "Bufo bufo", "Common toad",
            "Large brown toad with warty skin. In early spring it walks back to the pond in which it hatched."),

        new("Ursidae", "Ursus arctos", "Brown bear",
            "The largest predator of the Dinaric forests. Locations of dens and feeding places must not be made public.",
            IsSensitive: true),
        new("Canidae", "Vulpes vulpes", "Red fox",
            "Adaptable predator found from mountain forests to the edges of towns, active mostly at dusk and at night."),
        new("Cervidae", "Capreolus capreolus", "Roe deer",
            "Small deer of forest edges and meadows. Only the bucks have antlers, which they lose in autumn."),

        new("Orchidaceae", "Orchis militaris", "Military orchid",
            "Orchid of dry limestone meadows that flowers in May and June. The sepals form a pale helmet above the lip."),
        new("Lamiaceae", "Salvia pratensis", "Meadow clary",
            "Perennial of dry meadows with dark blue flowers that are visited by bumblebees from May to July."),
        new("Ranunculaceae", "Helleborus odorus", "Fragrant hellebore",
            "Green-flowered hellebore of forest edges and scrub, one of the first plants to flower at the end of winter."),
        new("Pinaceae", "Picea omorika", "Serbian spruce",
            "Narrow conifer that grows wild only around the middle course of the Drina. Its few natural stands are protected.",
            IsSensitive: true),
        new("Fagaceae", "Fagus sylvatica", "European beech",
            "The main tree of the mountain forests in Bosnia and Herzegovina, with smooth grey bark and dense shade."),
        new("Aspleniaceae", "Asplenium trichomanes", "Maidenhair spleenwort",
            "Small evergreen fern with a dark, shiny stalk that grows in cracks of rocks and old walls."),
    ];
}
