using eTeren.Model.Constants;

namespace eTeren.Database.Seed;

public sealed record CitySeed(string Name, string Country, double Latitude, double Longitude);

public sealed record FamilySeed(string Name, IReadOnlyList<string> Genera);

public sealed record SubcategorySeed(string Name, IReadOnlyList<FamilySeed> Families);

public sealed record CategorySeed(string Name, IReadOnlyList<SubcategorySeed> Subcategories);

public sealed record UserSeed(
    string Username,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string Country,
    string City,
    string? Occupation,
    string? Title,
    bool IsVerifiedResearcher,
    IReadOnlyList<string> Roles);

public static class ReferenceData
{
    private const string BosniaAndHerzegovina = "Bosnia and Herzegovina";

    // Password of the test accounts required by the course rules.
    public const string TestPassword = "test";

    public static readonly IReadOnlyList<string> Countries =
        [BosniaAndHerzegovina, "Croatia", "Serbia", "Montenegro", "Slovenia"];

    public static readonly IReadOnlyList<CitySeed> Cities =
    [
        new("Sarajevo", BosniaAndHerzegovina, 43.8563, 18.4131),
        new("Banja Luka", BosniaAndHerzegovina, 44.7722, 17.1910),
        new("Tuzla", BosniaAndHerzegovina, 44.5384, 18.6671),
        new("Zenica", BosniaAndHerzegovina, 44.2034, 17.9077),
        new("Mostar", BosniaAndHerzegovina, 43.3438, 17.8078),
        new("Bihać", BosniaAndHerzegovina, 44.8169, 15.8708),
        new("Brčko", BosniaAndHerzegovina, 44.8727, 18.8106),
        new("Bijeljina", BosniaAndHerzegovina, 44.7570, 19.2150),
        new("Prijedor", BosniaAndHerzegovina, 44.9799, 16.7140),
        new("Trebinje", BosniaAndHerzegovina, 42.7119, 18.3442),
        new("Doboj", BosniaAndHerzegovina, 44.7349, 18.0843),
        new("Cazin", BosniaAndHerzegovina, 44.9669, 15.9431),
        new("Livno", BosniaAndHerzegovina, 43.8269, 17.0075),
        new("Konjic", BosniaAndHerzegovina, 43.6519, 17.9611),
        new("Travnik", BosniaAndHerzegovina, 44.2264, 17.6658),
        new("Goražde", BosniaAndHerzegovina, 43.6667, 18.9764),
        new("Foča", BosniaAndHerzegovina, 43.5065, 18.7743),
        new("Jajce", BosniaAndHerzegovina, 44.3420, 17.2706),
        new("Visoko", BosniaAndHerzegovina, 43.9889, 18.1781),
        new("Gradačac", BosniaAndHerzegovina, 44.8789, 18.4264),
        new("Široki Brijeg", BosniaAndHerzegovina, 43.3833, 17.5944),
        new("Stolac", BosniaAndHerzegovina, 43.0844, 17.9583),
        new("Neum", BosniaAndHerzegovina, 42.9233, 17.6156),
        new("Bugojno", BosniaAndHerzegovina, 44.0572, 17.4508),
        new("Zvornik", BosniaAndHerzegovina, 44.3867, 19.1028),
        new("Zagreb", "Croatia", 45.8150, 15.9819),
        new("Split", "Croatia", 43.5081, 16.4402),
        new("Belgrade", "Serbia", 44.7866, 20.4489),
        new("Podgorica", "Montenegro", 42.4304, 19.2594),
        new("Ljubljana", "Slovenia", 46.0569, 14.5058),
    ];

    // Category -> Subcategory -> Family -> Genus.
    public static readonly IReadOnlyList<CategorySeed> Taxonomy =
    [
        new("Animals",
        [
            new("Orthoptera",
            [
                new("Acrididae", ["Calliptamus", "Oedipoda", "Chorthippus", "Pezotettix", "Anacridium", "Stenobothrus"]),
                new("Tettigoniidae", ["Saga", "Tettigonia", "Decticus", "Pholidoptera"]),
                new("Gryllidae", ["Gryllus", "Oecanthus"]),
            ]),
            new("Lepidoptera",
            [
                new("Papilionidae", ["Papilio", "Iphiclides", "Parnassius"]),
                new("Nymphalidae", ["Vanessa", "Aglais", "Melanargia"]),
                new("Pieridae", ["Pieris", "Gonepteryx"]),
            ]),
            new("Coleoptera",
            [
                new("Lucanidae", ["Lucanus"]),
                new("Carabidae", ["Carabus"]),
                new("Coccinellidae", ["Coccinella"]),
            ]),
            new("Birds",
            [
                new("Accipitridae", ["Aquila", "Buteo"]),
                new("Picidae", ["Dendrocopos", "Picus"]),
                new("Corvidae", ["Corvus", "Garrulus"]),
            ]),
            new("Reptiles",
            [
                new("Lacertidae", ["Podarcis", "Lacerta"]),
                new("Viperidae", ["Vipera"]),
                new("Testudinidae", ["Testudo"]),
            ]),
            new("Amphibians",
            [
                new("Salamandridae", ["Salamandra"]),
                new("Bufonidae", ["Bufo"]),
                new("Ranidae", ["Rana"]),
            ]),
            new("Mammals",
            [
                new("Ursidae", ["Ursus"]),
                new("Canidae", ["Canis", "Vulpes"]),
                new("Cervidae", ["Capreolus"]),
            ]),
        ]),
        new("Plants",
        [
            new("Flowering plants",
            [
                new("Orchidaceae", ["Orchis", "Ophrys"]),
                new("Lamiaceae", ["Thymus", "Salvia"]),
                new("Asteraceae", ["Centaurea"]),
                new("Ranunculaceae", ["Helleborus"]),
            ]),
            new("Trees and shrubs",
            [
                new("Pinaceae", ["Picea", "Pinus"]),
                new("Fagaceae", ["Fagus", "Quercus"]),
                new("Sapindaceae", ["Acer"]),
            ]),
            new("Ferns",
            [
                new("Aspleniaceae", ["Asplenium"]),
                new("Dryopteridaceae", ["Dryopteris"]),
            ]),
        ]),
    ];

    public static readonly IReadOnlyList<string> Habitats =
    [
        "Dry meadow", "Wet meadow", "Deciduous forest", "Coniferous forest", "Mixed forest", "Riverbank",
        "Lake shore", "Karst rocky ground", "Mountain pasture", "Farmland", "Urban area", "Cave",
    ];

    public static readonly IReadOnlyList<string> Sexes = ["Male", "Female", "Mixed"];

    public static readonly IReadOnlyList<string> LifeStages =
        ["Egg", "Larva", "Nymph", "Pupa", "Juvenile", "Adult", "Seedling", "Flowering", "Fruiting"];

    public static readonly IReadOnlyList<string> ObservationMethods = ["Seen", "Heard", "Caught", "Remains", "Tracks"];

    public static readonly IReadOnlyList<string> Occupations =
    [
        "Biologist", "Entomologist", "Ornithologist", "Botanist", "Ecologist", "Forester",
        "Biology student", "Teacher", "Nature photographer", "Amateur naturalist",
    ];

    public static readonly IReadOnlyList<string> TripDifficulties = ["Easy", "Moderate", "Hard"];

    public static readonly IReadOnlyList<UserSeed> TestUsers =
    [
        new("desktop", "Amra", "Selimović", "desktop@example.com", "+38761100200", BosniaAndHerzegovina, "Sarajevo",
            null, null, false, [Roles.Admin]),
        new("mobile", "Emina", "Kovač", "mobile@example.com", "+38762300400", BosniaAndHerzegovina, "Mostar",
            "Biology student", null, false, [Roles.User]),
        new("researcher", "Amar", "Hodžić", "researcher@example.com", "+38763500600", BosniaAndHerzegovina, "Mostar",
            "Entomologist", "Dr.", true, [Roles.User, Roles.Researcher]),
    ];
}
